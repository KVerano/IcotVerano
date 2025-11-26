(function () {
  const params = new URLSearchParams(location.search);
  const id = params.get('id');
  const form = document.getElementById('editBookForm');
  const msg = document.getElementById('message');

  function showMessage(text, type='error') {
    msg.innerHTML = <div class="alert ${type==='success' ? 'success' : 'error'}">${text}</div>;
    setTimeout(()=> msg.innerHTML='', 5000);
  }

  if (!id) {
    showMessage('No book id specified in URL.', 'error');
    return;
  }

  async function load() {
    try {
      const book = await window.api.getBook(id);
      // support different property names
      const title = book.title ?? book.Title;
      const author = book.author ?? book.Author;
      const copies = book.copies ?? book.Copies ?? 0;

      document.getElementById('bookId').value = id;
      document.getElementById('title').value = title;
      document.getElementById('author').value = author;
      document.getElementById('copies').value = copies;
    } catch (err) {
      console.error(err);
      showMessage('Failed to load book: ' + (err.message || ''), 'error');
    }
  }

  function validate(title, author, copies) {
    if (!title) return 'Title is required.';
    if (!author) return 'Author is required.';
    if (copies === '' || copies == null) return 'Copies is required.';
    if (!Number.isInteger(+copies) || +copies < 0) return 'Copies must be a non-negative integer.';
    return null;
  }

  form.addEventListener('submit', async (e) => {
    e.preventDefault();
    const title = document.getElementById('title').value.trim();
    const author = document.getElementById('author').value.trim();
    const copiesRaw = document.getElementById('copies').value.trim();
    const err = validate(title, author, copiesRaw);
    if (err) { showMessage(err, 'error'); return; }

    const copies = parseInt(copiesRaw, 10);
    const btn = form.querySelector('button[type="submit"]');
    try {
      btn.disabled = true;
      btn.textContent = 'Updating...';
      await window.api.updateBook(id, { title, author, copies });
      showMessage('Book updated successfully.', 'success');
      setTimeout(()=> window.location.href = 'books.html', 700);
    } catch (error) {
      console.error(error);
      showMessage('Failed to update: ' + (error.message || ''), 'error');
      btn.disabled = false;
      btn.textContent = 'Update';
    }
  });

  load();
})();