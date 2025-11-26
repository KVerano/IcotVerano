const API_BASE = window.API_BASE_URL || (location.protocol + '//' + location.hostname + (location.port ? ':'+location.port : '') ) + '/api';
const BOOKS_URL = ${API_BASE}/books;

async function handleResponse(res) {
  const contentType = res.headers.get('content-type') || '';
  const body = contentType.includes('application/json') ? await res.json().catch(()=>null) : await res.text().catch(()=>null);
  if (!res.ok) {
    const msg = (body && (body.message || body.error || body)) || HTTP ${res.status};
    const err = new Error(msg);
    err.status = res.status;
    err.body = body;
    throw err;
  }
  return body;
}

async function getBooks() {
  const res = await fetch(BOOKS_URL);
  return handleResponse(res);
}

async function getBook(id) {
  const res = await fetch(${BOOKS_URL}/${id});
  return handleResponse(res);
}

async function createBook(book) {
  const res = await fetch(BOOKS_URL, {
    method: 'POST',
    headers: {'Content-Type':'application/json'},
    body: JSON.stringify(book)
  });
  return handleResponse(res);
}

async function updateBook(id, book) {
  const res = await fetch(${BOOKS_URL}/${id}, {
    method: 'PUT',
    headers: {'Content-Type':'application/json'},
    body: JSON.stringify(book)
  });
  return handleResponse(res);
}

async function deleteBook(id) {
  const res = await fetch(${BOOKS_URL}/${id}, { method: 'DELETE' });
  return handleResponse(res);
}

// expose for non-module usage
window.api = {
  getBooks, getBook, createBook, updateBook, deleteBook
};