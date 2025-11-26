(async function () {
  const tbody = document.querySelector('#booksTable tbody');
  const msg = document.getElementById('message');

  function showMessage(text, type = 'error') {
    msg.innerHTML = <div class="alert ${type==='success' ? 'success' : 'error'}">${text}</div>;
    setTimeout(()=> msg.innerHTML = '', 5000);
  }

  function rowFor(book) {
    // Support both PascalCase and camelCase responses
    const id = book.id ?? book.id ?? book.Id ?? book.bookId ?? book.BookId;
    const title = book.title ?? book.Title;
    const author = book.author ?? book.Author;
    const copies = (book.copies ?? book.Copies) ?? '-';

    return `
      <tr data-id="${id}">
        <td>${id}</td>
        <td>${escapeHtml(title)}</td>
        <td>${escapeHtml(author)}</td>
        <td>${copies}</td>
        <td class="actions small">
          <a href="edit-book.html?id=${id}">Edit</a>
          <button data-action="delete">Delete</button>
        </td>
      </tr>
    `;
  }

  function escapeHtml(str = '') {
    return String(str).replace(/[&<>"']/g, (m) => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[m]));
  }

  async function load() {
    try {
      tbody.innerHTML = <tr><td colspan="5" class="small">Loading...</td></tr>;
      const books = await window.api.getBooks();
      if (!books || books.length === 0) {
        tbody.innerHTML = <tr><td colspan="5" class="small">No books found.</td></tr>;
        return;
      }
      tbody.innerHTML = books.map(rowFor).join('');
    } catch (err) {
      console.error(err);
      tbody.innerHTML = <tr><td colspan="5" class="small">Failed to load books.</td></tr>;
      showMessage('Could not fetch books. ' + (err.message || ''), 'error');
    }
  }

  // delegate delete
  tbody.addEventListener('click', async (e) => {
    const btn = e.target.closest('button[data-action="delete"]');
    if (!btn) return;
    const tr = btn.closest('tr');
    const id = tr.dataset.id;
    if (!id) return;

    if (!confirm('Delete this book? This action cannot be undone.')) return;

    try {
      btn.disabled = true;
      btn.textContent = 'Deleting...';
      await window.api.deleteBook(id);
      showMessage('Book deleted successfully.', 'success');
      await load();
    } catch (err) {
      console.error(err);
      showMessage('Failed to delete: ' + (err.message || ''), 'error');
      btn.disabled = false;
      btn.textContent = 'Delete';
    }
  });

  // initial load
  load();
})();