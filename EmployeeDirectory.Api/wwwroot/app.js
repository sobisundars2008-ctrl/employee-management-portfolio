const status = document.querySelector('#status');
const rows = document.querySelector('#employee-rows');
const form = document.querySelector('#employee-form');
const departmentFilter = document.querySelector('#department-filter');
const departmentInput = document.querySelector('#department-id');
const cancelButton = document.querySelector('#cancel-edit');
let departments = [];

function announce(message, isError = false) {
  status.textContent = message;
  status.classList.toggle('error', isError);
}

async function request(url, options) {
  const response = await fetch(url, options);
  if (!response.ok) {
    if (response.status === 400) {
      const problem = await response.json();
      throw new Error(Object.values(problem.errors ?? {}).flat().join(' ')
        || problem.title || 'Please review the submitted information.');
    }
    if (response.status === 404) throw new Error('That employee record was not found. Refresh and try again.');
    throw new Error(`Request failed (${response.status}). Please try again.`);
  }
  return response.status === 204 ? null : response.json();
}

function addOption(select, value, text) {
  const option = document.createElement('option');
  option.value = value;
  option.textContent = text;
  select.append(option);
}

async function loadDepartments() {
  departments = await request('/api/departments');
  for (const department of departments) {
    addOption(departmentFilter, department.id, department.name);
    addOption(departmentInput, department.id, department.name);
  }
}

function makeCell(text) {
  const cell = document.createElement('td');
  cell.textContent = text;
  return cell;
}

function makeAction(label, className, action) {
  const button = document.createElement('button');
  button.type = 'button';
  button.className = className;
  button.textContent = label;
  button.addEventListener('click', action);
  return button;
}

async function loadEmployees() {
  const params = new URLSearchParams();
  const query = document.querySelector('#search').value.trim();
  if (query) params.set('query', query);
  if (departmentFilter.value) params.set('departmentId', departmentFilter.value);
  if (document.querySelector('#active-only').checked) params.set('activeOnly', 'true');

  const employees = await request(`/api/employees?${params}`);
  rows.replaceChildren();
  if (employees.length === 0) {
    const row = document.createElement('tr');
    const cell = makeCell('No employees match your filters.');
    cell.colSpan = 6;
    row.append(cell);
    rows.append(row);
    return;
  }

  for (const employee of employees) {
    const row = document.createElement('tr');
    row.append(makeCell(`${employee.firstName} ${employee.lastName}`));
    row.append(makeCell(employee.email));
    row.append(makeCell(employee.departmentName));
    row.append(makeCell(employee.hireDate));
    row.append(makeCell(employee.isActive ? 'Active' : 'Inactive'));
    const actions = document.createElement('td');
    actions.className = 'actions';
    actions.append(makeAction('Edit', 'secondary', () => beginEdit(employee)));
    actions.append(makeAction('Delete', 'danger', () => removeEmployee(employee)));
    row.append(actions);
    rows.append(row);
  }
}

function beginEdit(employee) {
  document.querySelector('#employee-id').value = employee.id;
  document.querySelector('#first-name').value = employee.firstName;
  document.querySelector('#last-name').value = employee.lastName;
  document.querySelector('#email').value = employee.email;
  departmentInput.value = employee.departmentId;
  document.querySelector('#hire-date').value = employee.hireDate;
  document.querySelector('#is-active').checked = employee.isActive;
  document.querySelector('#form-heading').textContent = `Edit ${employee.firstName} ${employee.lastName}`;
  document.querySelector('#save-button').textContent = 'Save changes';
  cancelButton.hidden = false;
  document.querySelector('#first-name').focus();
}

function resetForm() {
  form.reset();
  document.querySelector('#employee-id').value = '';
  document.querySelector('#form-heading').textContent = 'Add an employee';
  document.querySelector('#save-button').textContent = 'Save employee';
  cancelButton.hidden = true;
}

async function removeEmployee(employee) {
  if (!window.confirm(`Delete ${employee.firstName} ${employee.lastName}?`)) return;
  try {
    await request(`/api/employees/${employee.id}`, { method: 'DELETE' });
    announce('Employee deleted.');
    await loadEmployees();
  } catch (error) {
    announce(error.message, true);
  }
}

form.addEventListener('submit', async event => {
  event.preventDefault();
  const id = document.querySelector('#employee-id').value;
  const payload = {
    firstName: document.querySelector('#first-name').value,
    lastName: document.querySelector('#last-name').value,
    email: document.querySelector('#email').value,
    departmentId: Number(departmentInput.value),
    hireDate: document.querySelector('#hire-date').value,
    isActive: document.querySelector('#is-active').checked
  };
  try {
    await request(id ? `/api/employees/${id}` : '/api/employees', {
      method: id ? 'PUT' : 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });
    announce(id ? 'Employee updated.' : 'Employee added.');
    resetForm();
    await loadEmployees();
    document.querySelector('#directory-heading').focus();
  } catch (error) {
    announce(error.message, true);
  }
});

cancelButton.addEventListener('click', resetForm);
for (const control of [document.querySelector('#search'), departmentFilter, document.querySelector('#active-only')]) {
  control.addEventListener(control.type === 'search' ? 'input' : 'change', () => {
    loadEmployees().catch(error => announce(error.message, true));
  });
}

(async function initialize() {
  try {
    await loadDepartments();
    await loadEmployees();
  } catch (error) {
    announce(error.message, true);
  }
})();
