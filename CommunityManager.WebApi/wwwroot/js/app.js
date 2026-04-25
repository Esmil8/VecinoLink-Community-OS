const API_BASE_URL = '/api';

const loginView = document.getElementById('login-view');
const dashboardView = document.getElementById('dashboard-view');
const loginForm = document.getElementById('login-form');
const emailInput = document.getElementById('email');
const passwordInput = document.getElementById('password');
const btnLogin = document.getElementById('btn-login');
const loginError = document.getElementById('login-error');

const registerView = document.getElementById('register-view');
const registerForm = document.getElementById('register-form');
const regEmailInput = document.getElementById('reg-email');
const regPasswordInput = document.getElementById('reg-password');
const regConfirmPasswordInput = document.getElementById('reg-confirm-password');
const btnRegister = document.getElementById('btn-register');
const registerError = document.getElementById('register-error');
const registerSuccess = document.getElementById('register-success');
const linkToRegister = document.getElementById('link-to-register');
const linkToLogin = document.getElementById('link-to-login');

const btnLogout = document.getElementById('btn-logout');
const userBadge = document.getElementById('user-role-text');
const navMeetings = document.getElementById('nav-meetings');
const navWorktasks = document.getElementById('nav-worktasks');
const navMembers = document.getElementById('nav-members');
const navAgreements = document.getElementById('nav-agreements');
const btnNewItem = document.getElementById('btn-new-item');

const modal = document.getElementById('general-modal');
const btnCloseModal = document.getElementById('btn-close-modal');
const modalTitle = document.getElementById('modal-title');
const entityForms = document.querySelectorAll('.entity-form');
const currentSectionTitle = document.getElementById('current-section-title');
const tableHead = document.getElementById('table-head');
const tableBody = document.getElementById('table-body');
const loader = document.getElementById('data-loader');
const emptyState = document.getElementById('empty-state');
const table = document.getElementById('data-table');

let token = localStorage.getItem('jwt_token');
let currentEntity = 'meetings';
let rolesCache = {};
let currentMembersData = [];
document.getElementById('member-search-input')?.addEventListener('input', (e) => {
    const term = e.target.value.toLowerCase().trim();
    const rows = tableBody.querySelectorAll('tr');

    rows.forEach(row => {
        const text = row.innerText.toLowerCase();
        row.style.display = text.includes(term) ? '' : 'none';
    });
});


const init = () => {
    if (token) {
        showDashboard();
        loadData(currentEntity);
        loadActivityTypes();
        loadRoles();
    } else {
        showLogin();
    }
};

const loadRoles = async () => {
    const select = document.getElementById('select-member-role');
    try {
        const roles = await apiFetch('/Roles');
        rolesCache = {}; // Reset cache
        if (select) select.innerHTML = '<option value="" disabled selected>Selecciona un rol...</option>';

        roles.forEach(r => {
            rolesCache[r.roleId] = r.name;
            if (select) select.innerHTML += `<option value="${r.roleId}">${htmlEncode(r.name)}</option>`;
        });
    } catch (err) {
        if (select) select.innerHTML = '<option value="" disabled>Error de carga</option>';
    }
};

const loadActivityTypes = async () => {
    const select = document.getElementById('select-activity-type');
    if (!select) return;
    try {
        const types = await apiFetch('/ActivityTypes');
        select.innerHTML = '<option value="" disabled selected>Selecciona una opción...</option>';
        types.forEach(t => {
            select.innerHTML += `<option value="${t.activityTypeId}">${t.description || t.name || 'Opción ' + t.activityTypeId}</option>`;
        });
    } catch (err) {
        select.innerHTML = '<option value="" disabled>Error de carga</option>';
    }
};

const showLogin = () => {
    loginView.classList.add('active-view');
    loginView.classList.remove('hidden');
    registerView.classList.remove('active-view');
    setTimeout(() => registerView.classList.add('hidden'), 400);
    dashboardView.classList.remove('active-view');
    setTimeout(() => dashboardView.classList.add('hidden'), 400);
};

const showToast = (message, type = 'success') => {
    const container = document.getElementById('toast-container');
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;

    const icon = type === 'success' ? 'check-circle' : 'alert-circle';
    toast.innerHTML = `
        <i data-lucide="${icon}"></i>
        <span>${message}</span>
    `;

    container.appendChild(toast);
    lucide.createIcons();

    setTimeout(() => toast.classList.add('show'), 10);

    setTimeout(() => {
        toast.classList.remove('show');
        setTimeout(() => toast.remove(), 300);
    }, 4000);
};

const showRegister = () => {
    registerView.classList.add('active-view');
    registerView.classList.remove('hidden');
    loginView.classList.remove('active-view');
    setTimeout(() => loginView.classList.add('hidden'), 400);
    dashboardView.classList.remove('active-view');
    setTimeout(() => dashboardView.classList.add('hidden'), 400);
};

const showDashboard = () => {
    dashboardView.classList.remove('hidden');
    setTimeout(() => {
        dashboardView.classList.add('active-view');
        loginView.classList.remove('active-view');
        setTimeout(() => loginView.classList.add('hidden'), 400);
    }, 50);
};

const setAuthToken = (newToken, roles) => {
    token = newToken;
    localStorage.setItem('jwt_token', token);
    if (roles) localStorage.setItem('user_roles', JSON.stringify(roles));

    if (roles && roles.length > 0 && userBadge) {
        userBadge.textContent = "Rol: " + roles[0];
    }
};

const logout = () => {
    token = null;
    localStorage.removeItem('jwt_token');
    showLogin();
};


const apiFetch = async (endpoint, options = {}) => {
    if (!token) throw new Error('No estás autenticado');

    const headers = {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${token}`
    };

    const config = {
        ...options,
        headers: { ...headers, ...options.headers }
    };

    const response = await fetch(`${API_BASE_URL}${endpoint}`, config);

    if (response.status === 401 || response.status === 403) {
        logout();
        throw new Error('Sesión expirada o sin permisos');
    }

    if (!response.ok) {
        let errMsg = 'Error en el servidor';
        try { const errObj = await response.json(); errMsg = errObj.message || errMsg; } catch (e) { }
        throw new Error(errMsg);
    }

    const contentType = response.headers.get('content-type');
    if (contentType && contentType.includes('application/json')) {
        return response.json();
    }
    return null;
};


loginForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const email = emailInput.value.trim();
    const password = passwordInput.value;

    if (!email || !password) return;

    const originalBtnText = btnLogin.textContent;
    btnLogin.textContent = 'Autenticando...';
    btnLogin.disabled = true;
    loginError.classList.add('hidden');

    try {
        const res = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });

        if (!res.ok) {
            throw new Error('Credenciales incorrectas');
        }

        const data = await res.json();
        setAuthToken(data.token, data.roles);

        const userNameParts = email.split('@')[0];
        const displayUser = document.getElementById('display-user-name');
        if (displayUser) {
            displayUser.textContent = userNameParts.charAt(0).toUpperCase() + userNameParts.slice(1);
        }

        showDashboard();
        loadData(currentEntity);
        loadActivityTypes();
        lucide.createIcons();

        emailInput.value = '';
        passwordInput.value = '';
    } catch (err) {
        loginError.textContent = err.message;
        loginError.classList.remove('hidden');
    } finally {
        btnLogin.textContent = originalBtnText;
        btnLogin.disabled = false;
    }
});

linkToRegister.addEventListener('click', (e) => {
    e.preventDefault();
    showRegister();
});

linkToLogin.addEventListener('click', (e) => {
    e.preventDefault();
    showLogin();
});

registerForm.addEventListener('submit', async (e) => {
    e.preventDefault();

    const email = regEmailInput.value.trim();
    const password = regPasswordInput.value;
    const confirmPassword = regConfirmPasswordInput.value;

    const role = document.getElementById('reg-role').value;

    if (!email || !password || !confirmPassword || !role) return;

    if (password !== confirmPassword) {
        registerError.textContent = 'Las contraseñas no coinciden';
        registerError.classList.remove('hidden');
        return;
    }

    const originalBtnText = btnRegister.textContent;
    btnRegister.textContent = 'Creando Cuenta...';
    btnRegister.disabled = true;
    registerError.classList.add('hidden');
    registerSuccess.classList.add('hidden');

    try {
        const res = await fetch(`${API_BASE_URL}/auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password, role })
        });

        if (!res.ok) {
            let errMsg = 'Error al registrar';
            try { const errObj = await res.json(); errMsg = errObj.message || errMsg; } catch (e) { }
            throw new Error(errMsg);
        }

        registerSuccess.classList.remove('hidden');

        setTimeout(() => {
            showLogin();
            emailInput.value = email;
            registerForm.reset();
            registerSuccess.classList.add('hidden');
        }, 2000);

    } catch (err) {
        registerError.textContent = err.message;
        registerError.classList.remove('hidden');
    } finally {
        btnRegister.textContent = originalBtnText;
        btnRegister.disabled = false;
    }
});

btnLogout.addEventListener('click', logout);


const navItems = document.querySelectorAll('.sidebar nav ul li');

const changeSection = (entityName, titleText, navItem) => {
    navItems.forEach(el => el.classList.remove('active'));
    navItem.parentElement.classList.add('active');
    currentSectionTitle.textContent = titleText;
    currentEntity = entityName;
    loadData(currentEntity);
};

navMeetings.addEventListener('click', (e) => {
    e.preventDefault();
    changeSection('meetings', 'Reuniones Activas', e.target);
});

navWorktasks.addEventListener('click', (e) => {
    e.preventDefault();
    changeSection('worktasks', 'Tareas Comunitarias', e.target);
});

navMembers.addEventListener('click', (e) => {
    e.preventDefault();
    changeSection('members', 'Directorio de Vecinos', e.target);
});

navAgreements.addEventListener('click', (e) => {
    e.preventDefault();
    changeSection('agreements', 'Acuerdos Previos', e.target);
});


const openModal = (formId, title) => {
    modalTitle.textContent = title;
    entityForms.forEach(f => f.classList.add('hidden'));
    const form = document.getElementById(formId);
    if (form) {
        form.classList.remove('hidden');
        if (form.tagName === 'FORM') form.reset();
        const err = form.querySelector('.error-msg');
        if (err) err.classList.add('hidden');
    }
    modal.classList.remove('hidden');
};

window.closeModal = () => {
    if (modal) modal.classList.add('hidden');
};

if (btnCloseModal) btnCloseModal.addEventListener('click', closeModal);

if (btnNewItem) btnNewItem.addEventListener('click', () => {
    if (currentEntity === 'meetings') openModal('form-meetings', 'Programar Reunión');
    if (currentEntity === 'worktasks') openModal('form-worktasks', 'Nueva Tarea Comunitaria');
    if (currentEntity === 'members') openModal('form-members', 'Añadir Vecino');
    if (currentEntity === 'agreements') showToast('Selecciona una reunión para añadir un acuerdo.', 'error');
});

const handleFormSubmit = async (e, entityUrl) => {
    e.preventDefault();
    const form = e.target;
    const btn = form.querySelector('button[type="submit"]');
    const errorMsg = form.querySelector('.error-msg');

    const formData = new FormData(form);
    const payload = Object.fromEntries(formData.entries());

    // Parsear numeros excepto identityId o strings
    for (let key in payload) {
        if (payload[key] !== '' && !isNaN(payload[key])) {
            const skipKeys = ['nationalId', 'identityId', 'description', 'location', 'name', 'lastName', 'email', 'address'];
            if (!skipKeys.includes(key)) {
                // Si es costo/presupuesto se usa float para evitar errores de truncado
                if (key.toLowerCase().includes('cost') || key.toLowerCase().includes('budget')) {
                    payload[key] = parseFloat(payload[key]);
                } else {
                    payload[key] = parseInt(payload[key]);
                }
            }
        }
    }

    if (entityUrl === 'worktasks') {
        const wtPayload = {
            Title: payload.description ? payload.description.substring(0, 50) : "Nueva Tarea",
            Description: payload.description || "",
            Location: payload.location || "N/A",
            CostBudget: payload.costBudget || 0,
            ScheduledDate: new Date().toISOString(),
            ActivityTypeId: 3,
            AssigneeId: 1,
            StatusId: 1
        };
        Object.assign(payload, wtPayload);
    }

    try {
        await apiFetch(`/${entityUrl}`, {
            method: 'POST',
            body: JSON.stringify(payload)
        });
        closeModal();
        loadData(currentEntity);
    } catch (err) {
        errorMsg.textContent = err.message;
        errorMsg.classList.remove('hidden');
    } finally {
        btn.textContent = origText;
        btn.disabled = false;
    }
};

document.getElementById('form-members')?.addEventListener('submit', (e) => handleFormSubmit(e, 'members'));
document.getElementById('form-meetings')?.addEventListener('submit', (e) => handleFormSubmit(e, 'meetings'));
document.getElementById('form-worktasks')?.addEventListener('submit', (e) => handleFormSubmit(e, 'worktasks'));
document.getElementById('form-agreements')?.addEventListener('submit', (e) => handleFormSubmit(e, 'agreements'));

window.openAttendance = async (meetingId) => {
    document.getElementById('att-meeting-id').textContent = meetingId;
    const container = document.getElementById('attendance-members-list');
    container.innerHTML = '<p style="color:white;text-align:center;">Cargando...</p>';
    openModal('attendance-view', 'Control de Asistencia');

    try {
        const members = await apiFetch('/members');
        container.innerHTML = '';
        members.forEach(m => {
            container.innerHTML += `
                <div class="checklist-item">
                    <input type="checkbox" id="chk-m-${m.memberId}" value="${m.memberId}">
                    <label for="chk-m-${m.memberId}">${htmlEncode(m.name)}</label>
                </div>
            `;
        });
        document.getElementById('btn-save-attendance').dataset.meetingId = meetingId;
    } catch (e) { container.innerHTML = 'Error cargando miembros.'; }
};

window.openAgreement = (meetingId) => {
    document.getElementById('agreement-meeting-id').value = meetingId;
    openModal('form-agreements', 'Nuevo Acuerdo de Reunión');
};

document.getElementById('btn-save-attendance')?.addEventListener('click', async (e) => {
    const btn = e.target;
    const meetingId = parseInt(btn.dataset.meetingId);
    const checkboxes = document.querySelectorAll('#attendance-members-list input[type=checkbox]:checked');
    const errorMsg = document.querySelector('#attendance-view .error-msg');

    if (checkboxes.length === 0) {
        errorMsg.textContent = "Selecciona al menos un miembro.";
        errorMsg.classList.remove('hidden');
        return;
    }

    const memberIds = Array.from(checkboxes).map(c => parseInt(c.value));
    const origText = btn.textContent;
    btn.textContent = 'Guardando...';
    btn.disabled = true;
    errorMsg.classList.add('hidden');

    try {
        for (let id of memberIds) {
            try {
                await apiFetch('/attendances', {
                    method: 'POST',
                    body: JSON.stringify({ meetingId: meetingId, memberId: id, isPresent: true, note: "" })
                });
            } catch (err) {
                if (err.message.toLocaleLowerCase().includes('error') && !err.message.includes('ya existe')) {
                    throw err;
                }
            }
        }
        closeModal();
        showToast('¡Éxito! Asistencia guardada correctamente.');
    } catch (err) {
        errorMsg.textContent = "Error: El vecino ya fue registrado en esta reunión.";
        errorMsg.classList.remove('hidden');
        showToast('Error al registrar asistencia', 'error');
    } finally {
        btn.textContent = origText;
        btn.disabled = false;
    }
});

const loadData = async (entity) => {
    // Show loader
    table.classList.add('hidden');
    emptyState.classList.add('hidden');
    loader.classList.remove('hidden');

    try {
        const data = await apiFetch(`/${entity}`);
        renderTable(entity, data);
    } catch (err) {
        console.error(err);
        emptyState.innerHTML = `<p style="color:var(--danger)">Error al cargar datos: ${err.message}</p>`;
        emptyState.classList.remove('hidden');
    } finally {
        loader.classList.add('hidden');
    }
};

const renderTable = (entity, data) => {
    tableHead.innerHTML = '';
    tableBody.innerHTML = '';

    if (!document.getElementById('seed-btn-container')) {
        const btnContainer = document.createElement('div');
        btnContainer.id = 'seed-btn-container';
        btnContainer.style = 'margin-top: 15px; text-align: center;';
        btnContainer.innerHTML = `<p style="color: var(--text-muted); font-size: 0.8rem; margin-bottom: 10px;">Si es tu primera vez y no existen datos, puedes llenar la BD usando tu cliente de Base de Datos, o crear tipos desde Swagger.</p>`;
        emptyState.appendChild(btnContainer);
    }
    document.getElementById('members-filter-box')?.classList.add('hidden');

    if (!data || data.length === 0) {
        emptyState.classList.remove('hidden');
        return;
    }

    table.classList.remove('hidden');

    if (entity === 'meetings') {
        tableHead.innerHTML = `
            <th>ID</th>
            <th>Actividad</th>
            <th>Ubicación</th>
            <th>Inicia</th>
            <th>Estado</th>
            <th>Acciones</th>
        `;

        let nextEventFound = false;
        const now = new Date();
        const nextEventSpan = document.getElementById('next-event');

        data.forEach(item => {
            const tr = document.createElement('tr');
            const startDate = new Date(item.scheduledDate);

            const isPendingDate = !item.scheduledDate || startDate.getFullYear() < 1900;
            const dateStr = isPendingDate ? '<span style="color:var(--text-muted)">Pendiente de asignar</span>' : startDate.toLocaleString();

            const storedRoles = JSON.parse(localStorage.getItem('user_roles') || '[]');
            const canDelete = storedRoles.some(r => ['Presidente', 'Directiva', 'Directivo'].includes(r));

            tr.innerHTML = `
                <td style="cursor:pointer; color:var(--primary-color);" onclick="openMeetingDetails(${item.activityId})">#${item.activityId}</td>
                <td style="cursor:pointer; color:var(--text-main); font-weight:600;" onclick="openMeetingDetails(${item.activityId})">${htmlEncode(item.title)}</td>
                <td>${htmlEncode(item.location || '-')}</td>
                <td>${dateStr}</td>
                <td><span class="status-badge" style="background: #ecfdf5; color: #059669; border: 1px solid #10b98133;">
                    <span class="dot"></span> Activa
                </span></td>
                <td>
                   <div style="display:flex; gap:8px;">
                       ${storedRoles.some(r => r !== 'Vecino') ? `<button class="action-btn" title="Pasar Asistencia" onclick="openAttendance(${item.activityId})"><i data-lucide="check-square" style="width:14px; height:14px;"></i></button>` : ''}
                       <button class="action-btn" title="Ver Asistentes" onclick="viewAttendance(${item.activityId})" style="background: rgba(6, 182, 212, 0.1); border-color: rgba(6, 182, 212, 0.2); color: #0891b2;"><i data-lucide="eye" style="width:14px; height:14px;"></i></button>
                       <button class="action-btn" title="Firmar Acuerdo" onclick="openAgreement(${item.activityId})"><i data-lucide="file-text" style="width:14px; height:14px;"></i></button>
                       ${canDelete && storedRoles.some(r => r !== 'Vecino') ? `<button class="action-btn" title="Eliminar" onclick="deleteItem('meetings', ${item.activityId})" style="background: rgba(239, 68, 68, 0.1); border-color: rgba(239, 68, 68, 0.2); color: #ef4444;"><i data-lucide="trash-2" style="width:14px; height:14px;"></i></button>` : ''}
                   </div>
                </td>
            `;
            tableBody.appendChild(tr);
        });
        lucide.createIcons();
        lucide.createIcons();
        document.getElementById('dashboard-stats')?.classList.remove('hidden');
    }
    else if (entity === 'worktasks') {
        tableHead.innerHTML = `
            <th>ID</th>
            <th>Descripción</th>
            <th>Presupuesto</th>
            <th>Ubicación</th>
            <th>Acciones</th>
        `;
        document.getElementById('dashboard-stats')?.classList.add('hidden');

        const storedRolesW = JSON.parse(localStorage.getItem('user_roles') || '[]');
        const canDeleteTask = storedRolesW.some(r => ['Presidente', 'Directiva', 'Directivo'].includes(r));

        data.forEach(item => {
            const tr = document.createElement('tr');

            tr.innerHTML = `
                <td>#${item.activityId}</td>
                <td style="font-weight:500;">${htmlEncode(item.description || '-')}</td>
                <td>$${item.costBudget ? item.costBudget.toFixed(2) : '0.00'}</td>
                <td>${htmlEncode(item.location || '-')}</td>
                <td>
                    <div style="display:flex;gap:8px;">
                        <button class="action-btn" title="Marcar como Realizada" onclick="completeTask(${item.activityId})" style="background:rgba(16,185,129,0.1);border-color:rgba(16,185,129,0.2);color:#059669;">
                            <i data-lucide="check-circle" style="width:14px;height:14px;"></i>
                        </button>
                        ${canDeleteTask ? `<button class="action-btn" title="Eliminar Tarea" onclick="deleteItem('worktasks', ${item.activityId})" style="background:rgba(239,68,68,0.1);border-color:rgba(239,68,68,0.2);color:#ef4444;">
                            <i data-lucide="trash-2" style="width:14px;height:14px;"></i>
                        </button>` : ''}
                    </div>
                </td>
            `;
            tableBody.appendChild(tr);
        });
    }
    else if (entity === 'members') {
        tableHead.innerHTML = `
            <th>Vecino</th>
            <th>Cédula</th>
            <th>Correo</th>
            <th>Dirección</th>
            <th>Acciones</th>
        `;
        document.getElementById('dashboard-stats')?.classList.add('hidden');
        document.getElementById('members-filter-box')?.classList.remove('hidden');

        currentMembersData = data;

        const userRoles = JSON.parse(localStorage.getItem('user_roles') || '[]');
        const canDeleteMember = userRoles.some(r => ['Presidente', 'Directiva', 'Directivo'].includes(r));

        data.forEach(item => {
            const tr = document.createElement('tr');
            tr.style.cursor = 'pointer';
            tr.dataset.memberId = item.memberId;
            tr.dataset.name = (item.name || '') + ' ' + (item.lastName || '');
            tr.dataset.nationalId = item.nationalId || '-';
            tr.dataset.email = item.email || '-';
            tr.dataset.address = item.address || '-';
            tr.dataset.roleId = item.roleId || '';
            tr.dataset.initial = (item.name || '?')[0].toUpperCase();

            tr.innerHTML = `
                <td style="font-weight:600; color:var(--primary-color);">
                    <div style="display:flex; align-items:center; gap:10px;">
                        <div style="width:32px; height:32px; background:rgba(6,182,212,0.15); border-radius:50%; display:flex; align-items:center; justify-content:center; font-size:0.85rem; font-weight:700; color:#06b6d4;">
                            ${(item.name || '?')[0].toUpperCase()}
                        </div>
                        ${htmlEncode(item.name || '')} ${htmlEncode(item.lastName || '')}
                    </div>
                </td>
                <td>${htmlEncode(item.nationalId || '-')}</td>
                <td>${htmlEncode(item.email || '-')}</td>
                <td>${htmlEncode(item.address || '-')}</td>
                <td>
                    ${canDeleteMember ? `<button class="action-btn member-delete-btn" data-id="${item.memberId}" title="Eliminar Vecino" style="background:rgba(239,68,68,0.1);border-color:rgba(239,68,68,0.2);color:#ef4444;">
                        <i data-lucide="trash-2" style="width:14px;height:14px;"></i>
                    </button>` : ''}
                </td>
            `;
            tableBody.appendChild(tr);
        });

        tableBody.onclick = (e) => {
            const delBtn = e.target.closest('.member-delete-btn');
            if (delBtn) {
                e.stopPropagation();
                deleteItem('members', delBtn.dataset.id);
                return;
            }
            const row = e.target.closest('tr');
            if (!row || !row.dataset.memberId) return;

            document.getElementById('member-initials').textContent = row.dataset.initial;
            document.getElementById('detail-member-name').textContent = row.dataset.name.trim();
            document.getElementById('detail-member-role').textContent = rolesCache[row.dataset.roleId] || 'Vecino';
            document.getElementById('detail-member-id').textContent = row.dataset.nationalId;
            document.getElementById('detail-member-email').textContent = row.dataset.email;
            document.getElementById('detail-member-address').textContent = row.dataset.address;

            document.getElementById('member-details-modal').classList.remove('hidden');
        };
    }
    else if (entity === 'agreements') {
        const storedRoles = JSON.parse(localStorage.getItem('user_roles') || '[]');
        const canManage = storedRoles.some(r => ['Presidente', 'Directiva', 'Directivo'].includes(r));

        tableHead.innerHTML = `
            <th>ID</th>
            <th>Reunión</th>
            <th>Acuerdo Registrado</th>
            <th>Acciones</th>
        `;
        document.getElementById('dashboard-stats')?.classList.add('hidden');

        data.forEach(item => {
            const tr = document.createElement('tr');
            const isDone = item.isDone;
            if (isDone) tr.style.opacity = '0.5';

            tr.innerHTML = `
                <td style="cursor:pointer; color:var(--primary-color);" onclick="openAgreementDetails(${item.agreementId})">#${item.agreementId}</td>
                <td style="cursor:pointer;" onclick="openAgreementDetails(${item.agreementId})">Reunión #${item.meetingId}</td>
                <td style="cursor:pointer; font-weight:500;" onclick="openAgreementDetails(${item.agreementId})">
                    ${isDone ? '<span class="status-badge" style="background:rgba(16,185,129,0.1);color:#059669;border-color:rgba(16,185,129,0.2);margin-right:8px;">Realizado</span>' : ''}
                    ${htmlEncode(item.description || '-')}
                </td>
                <td>
                    <div style="display:flex;gap:8px;">
                        ${!isDone ? `<button class="action-btn" title="Marcar como Hecho" onclick="markAgreementDone(${item.agreementId})" style="background:rgba(16,185,129,0.1);border-color:rgba(16,185,129,0.2);color:#059669;">
                            <i data-lucide="check-circle" style="width:14px;height:14px;"></i>
                        </button>` : ''}
                        ${canManage ? `<button class="action-btn" title="Eliminar" onclick="deleteItem('agreements', ${item.agreementId})" style="background:rgba(239,68,68,0.1);border-color:rgba(239,68,68,0.2);color:#ef4444;">
                            <i data-lucide="trash-2" style="width:14px;height:14px;"></i>
                        </button>` : ''}
                    </div>
                </td>
            `;
            tableBody.appendChild(tr);
        });
    }

    if (typeof lucide !== 'undefined') lucide.createIcons();
};

window.viewAttendance = async (meetingId) => {
    document.getElementById('view-att-meeting-id').textContent = meetingId;
    const container = document.getElementById('attendance-view-list');
    container.innerHTML = '<div class="loader"></div>';
    openModal('view-attendance-modal', 'Lista de Asistencia');

    try {
        const attendees = await apiFetch(`/meetings/${meetingId}/attendees`);

        container.innerHTML = '';
        if (!attendees || attendees.length === 0) {
            container.innerHTML = `
                <div style="text-align:center; padding: 20px;">
                    <i data-lucide="users" style="width:40px; height:40px; color: var(--text-muted); opacity: 0.5; margin-bottom: 10px;"></i>
                    <p style="color:var(--text-muted)">Aún no se ha registrado asistencia para esta reunión</p>
                </div>
            `;
        } else {
            attendees.forEach(m => {
                container.innerHTML += `
                    <div class="checklist-item" style="border:none; background:rgba(255,255,255,0.02); margin-bottom:10px; border-radius:12px; padding: 12px 15px;">
                        <i data-lucide="user-check" style="color:var(--success); width:18px; height:18px; margin-right:12px;"></i>
                        <div style="display:flex; flex-direction:column;">
                            <span style="font-weight: 600; color: var(--text-main);">${htmlEncode(m.memberName)}</span>
                            <span style="font-size: 0.7rem; color: var(--text-muted);">Presente • ${new Date(m.checkInTime).toLocaleTimeString()}</span>
                        </div>
                    </div>
                `;
            });
        }
        lucide.createIcons();
    } catch (e) {
        container.innerHTML = `<p style="color:var(--danger); text-align:center;">Error al cargar la lista: ${e.message}</p>`;
    }
};

const htmlEncode = (str) => {
    const el = document.createElement('div');
    el.innerText = el.textContent = str;
    return el.innerHTML;
}

// Inicialización
init();
if (typeof lucide !== 'undefined') lucide.createIcons();

window.deleteItem = async (entity, id) => {
    if (!confirm('¿Estás seguro de que deseas eliminar este elemento?')) return;

    try {
        await apiFetch(`/${entity}/${id}`, { method: 'DELETE' });
        showToast('¡Éxito! Elemento eliminado.');
        loadData(currentEntity);
    } catch (e) {
        showToast(e.message, 'error');
    }
};

window.openMeetingDetails = async (id) => {
    try {
        const item = await apiFetch(`/meetings/${id}`);
        const detLoc = document.getElementById('det-location');
        const detDate = document.getElementById('det-date');
        const detDesc = document.getElementById('det-description');

        if (detLoc) detLoc.textContent = item.location || 'No especificada';
        if (detDate) detDate.textContent = item.scheduledDate ? new Date(item.scheduledDate).toLocaleString() : 'Pendiente';
        if (detDesc) detDesc.textContent = item.description || 'Sin descripción disponible';

        openModal('meeting-details-modal', item.title || 'Detalles de Reunión');
        if (typeof lucide !== 'undefined') lucide.createIcons();
    } catch (e) {
        showToast('No se pudieron cargar los detalles', 'error');
    }
};

window.openAgreementDetails = async (id) => {
    try {
        const item = await apiFetch(`/agreements/${id}`);
        const agrTitle = document.getElementById('agr-meeting-title');
        const agrDate = document.getElementById('agr-date');
        const agrDesc = document.getElementById('agr-description');

        if (agrTitle) agrTitle.textContent = item.meetingTitle || 'Reunión #' + item.meetingId;
        if (agrDate) agrDate.textContent = item.registrationDate ? new Date(item.registrationDate).toLocaleString() : 'N/A';
        if (agrDesc) agrDesc.textContent = item.description || 'Sin detalles';

        openModal('agreement-details-modal', 'Detalle de Acuerdo');
        if (typeof lucide !== 'undefined') lucide.createIcons();
    } catch (e) {
        showToast('Error al cargar detalle del acuerdo', 'error');
    }
};

window.completeTask = async (id) => {
    try {
        await apiFetch(`/worktasks/${id}`, {
            method: 'PUT',
            body: JSON.stringify({ StatusId: 3 })
        });
        showToast('¡Éxito! Tarea marcada como realizada.', 'success');
        loadData('worktasks');
    } catch (e) {
        showToast('No se pudo actualizar la tarea', 'error');
    }
};

window.markAgreementDone = async (id) => {
    try {
        await apiFetch(`/agreements/${id}`, {
            method: 'PUT',
            body: JSON.stringify({ IsDone: true })
        });
        showToast('¡Acuerdo marcado como realizado!', 'success');
        loadData('agreements');
    } catch (e) {
        showToast('No se pudo actualizar el acuerdo', 'error');
    }
};

window.openMemberDetails = (id) => {
    const member = currentMembersData.find(m => m.memberId === id);
    if (!member) return;

    const initials = ((member.name || '?')[0]).toUpperCase();
    document.getElementById('member-initials').textContent = initials;
    document.getElementById('detail-member-name').textContent = `${member.name || ''} ${member.lastName || ''}`.trim();
    document.getElementById('detail-member-role').textContent = rolesCache[member.roleId] || 'Vecino';
    document.getElementById('detail-member-id').textContent = member.nationalId || '-';
    document.getElementById('detail-member-email').textContent = member.email || '-';
    document.getElementById('detail-member-address').textContent = member.address || '-';

    document.getElementById('member-details-modal').classList.remove('hidden');
};

