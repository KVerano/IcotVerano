(function () {
  const form = document.getElementById('addBookForm');
  const msg = document.getElementById('message');

  function showMessage(text, type='error') {
    msg.innerHTML = <div class="alert ${type==='success' ? 'success' : 'error'}">${text}</div>;
    setTimeout(()=> msg.innerHTML='', 5000);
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
    const book = { title, author, copies };

    const btn = form.querySelector('button[type="submit"]');
    try {
      btn.disabled = true;
      btn.textContent = 'Saving...';
      await window.api.createBook(book);
      showMessage('Book added successfully.', 'success');
      // small delay so user sees success message
      setTimeout(()=> window.location.href = 'books.html', 700);
    } catch (error) {
      console.error(error);
      showMessage('Failed to add book: ' + (error.message || ''), 'error');
      btn.disabled = false;
      btn.textContent = 'Save';
    }
  });
})();