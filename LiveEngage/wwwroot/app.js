const API_BASE = '';

let token = null;
let currentUser = null;

// DOM refs
const authSection = document.getElementById('auth-section');
const loginForm = document.getElementById('login-form');
const registerForm = document.getElementById('register-form');
const dashboard = document.getElementById('dashboard');
const userNameSpan = document.getElementById('user-name');
const userRoleSpan = document.getElementById('user-role');
const instructorArea = document.getElementById('instructor-area');
const sessionDataDiv = document.getElementById('session-data');
const questionsArea = document.getElementById('questions-area');
const questionList = document.getElementById('question-list');

// Toggle auth forms
document.getElementById('show-register').addEventListener('click', () => {
    loginForm.style.display = 'none';
    registerForm.style.display = 'block';
});
document.getElementById('show-login').addEventListener('click', () => {
    loginForm.style.display = 'block';
    registerForm.style.display = 'none';
});

// Register
document.getElementById('register-btn').addEventListener('click', async () => {
    const username = document.getElementById('reg-username').value;
    const email = document.getElementById('reg-email').value;
    const password = document.getElementById('reg-password').value;
    const role = document.getElementById('reg-role').value;

    try {
        const res = await fetch(`${API_BASE}/api/auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, email, password, role })
        });

        if (res.ok) {
            alert('Registration successful! Please login.');
            loginForm.style.display = 'block';
            registerForm.style.display = 'none';
        } else {
            const err = await res.text();
            alert('Registration failed: ' + err);
        }
    } catch (error) {
        console.error('Register error:', error);
        alert('Registration failed. Check console for details.');
    }
});

// Login
document.getElementById('login-btn').addEventListener('click', async () => {
    const username = document.getElementById('login-username').value;
    const password = document.getElementById('login-password').value;

    try {
        const res = await fetch(`${API_BASE}/api/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ username, password })
        });

        if (res.ok) {
            const data = await res.json();
            token = data.token;
            currentUser = { username: data.username, role: data.role };
            localStorage.setItem('token', token);
            showDashboard();
        } else {
            const err = await res.text();
            alert('Login failed: ' + err);
        }
    } catch (error) {
        console.error('Login error:', error);
        alert('Login failed. Check console for details.');
    }
});

// Logout
document.getElementById('logout-btn').addEventListener('click', () => {
    localStorage.removeItem('token');
    token = null;
    currentUser = null;
    authSection.style.display = 'block';
    dashboard.style.display = 'none';
});

function showDashboard() {
    authSection.style.display = 'none';
    dashboard.style.display = 'block';
    userNameSpan.textContent = currentUser.username;
    userRoleSpan.textContent = currentUser.role;
    if (currentUser.role === 'Instructor') {
        instructorArea.style.display = 'block';
    } else {
        instructorArea.style.display = 'none';
    }
}

// Auto-login on page load
window.onload = () => {
    const saved = localStorage.getItem('token');
    if (saved) {
        token = saved;
        try {
            const payload = JSON.parse(atob(token.split('.')[1]));
            currentUser = { username: payload.unique_name, role: payload.role };
            showDashboard();
        } catch (e) {
            console.error('Invalid token:', e);
            localStorage.removeItem('token');
        }
    }
};

// Create Session (Instructor)
document.getElementById('create-session-btn').addEventListener('click', async () => {
    const title = document.getElementById('session-title').value || 'Classroom';
    try {
        const res = await fetch(`${API_BASE}/api/sessions/create`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ title })
        });
        if (res.ok) {
            const data = await res.json();
            document.getElementById('new-session-info').innerHTML =
                `<p>Session created! Code: <strong>${data.accessCode}</strong></p>`;
        } else {
            alert('Failed to create session.');
        }
    } catch (error) {
        console.error('Create session error:', error);
        alert('Failed to create session.');
    }
});

let currentSessionId = null;

document.getElementById('join-session-btn').addEventListener('click', async () => {
    const codeInput = document.getElementById('join-code');
    const code = codeInput.value.trim();

    console.log('Joining with code:', code);

    if (!code || code.length !== 6) {
        alert('Please enter a valid 6-digit session code.');
        return;
    }

    try {
        const url = `${API_BASE}/api/sessions/join/${code}`;
        console.log('Full URL:', url);

        const res = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            }
        });

        console.log('Response status:', res.status);

        if (res.ok) {
            const data = await res.json();
            console.log('Session data:', data);

            currentSessionId = data.id;
            sessionDataDiv.innerHTML = `<p>Joined: <strong>${data.title}</strong> (ID: ${data.id})</p>`;
            questionsArea.style.display = 'block';
            loadQuestions();
        } else {
            const error = await res.text();
            console.error('Error:', error);
            alert('Invalid session code. Please check and try again.');
        }
    } catch (error) {
        console.error('Join session error:', error);
        alert('Failed to join session. Check console for details.');
    }
});

// Post Question
document.getElementById('post-question-btn').addEventListener('click', async () => {
    if (!currentSessionId) return alert('Join a session first.');
    const content = document.getElementById('question-content').value;
    const isAnonymous = document.getElementById('anon-check').checked;
    if (!content.trim()) return alert('Please enter a question.');

    try {
        const res = await fetch(`${API_BASE}/api/questions`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${token}`
            },
            body: JSON.stringify({ sessionId: currentSessionId, content, isAnonymous })
        });
        if (res.ok) {
            document.getElementById('question-content').value = '';
            loadQuestions();
        } else {
            alert('Failed to post question.');
        }
    } catch (error) {
        console.error('Post question error:', error);
        alert('Failed to post question.');
    }
});

async function loadQuestions() {
    if (!currentSessionId) return;
    try {
        const res = await fetch(`${API_BASE}/api/questions/session/${currentSessionId}`);
        if (res.ok) {
            const qs = await res.json();
            questionList.innerHTML = qs.map(q => `
                <li>
                    <strong>${q.isAnonymous ? 'Anonymous' : 'User'}</strong>: ${q.content}
                    <span class="badge">${q.upvotes}</span>
                    ${q.isAnswered ? 'Answered' : ''}
                    ${!q.isAnswered ? `<button class="upvote-btn" data-id="${q.id}">Upvote</button>` : ''}
                </li>
            `).join('');

            document.querySelectorAll('.upvote-btn').forEach(btn => {
                btn.addEventListener('click', async () => {
                    const id = btn.dataset.id;
                    try {
                        const res = await fetch(`${API_BASE}/api/questions/${id}/upvote`, {
                            method: 'PUT',
                            headers: { 'Authorization': `Bearer ${token}` }
                        });
                        if (res.ok) loadQuestions();
                    } catch (error) {
                        console.error('Upvote error:', error);
                    }
                });
            });
        }
    } catch (error) {
        console.error('Load questions error:', error);
    }
}

// Refresh questions every 10 seconds
setInterval(() => {
    if (currentSessionId) loadQuestions();
}, 10000);