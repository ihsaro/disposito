// Shows what is typed in a password field while its eye is on.
// Listens to the whole document, as the page is updated in place while navigating.
const show = (button, isShown) => {
  button.parentElement.querySelector('input').type = isShown ? 'text' : 'password'
  button.firstElementChild.className = `bi ${isShown ? 'bi-eye-slash' : 'bi-eye'}`
  button.ariaLabel = button.title = isShown ? 'Hide password' : 'Show password'
}

document.addEventListener('click', ({ target }) => {
  const button = target.closest('[data-show-password]')

  if (button) show(button, button.parentElement.querySelector('input').type === 'password')

  // The space around the text looks like a part of the field, but isn't.
  if (target.matches('.form-adorn')) target.querySelector('input').focus()
})

// Blazor only checks the field being typed in, so the confirmation would still be said not to match once the
// password itself was corrected.
document.addEventListener('input', ({ target }) => {
  if (target.id === 'new-password')
    document.querySelector('#password-confirmation.invalid')?.dispatchEvent(new Event('input', { bubbles: true }))
})

// Browsers remember what is typed in other fields, to suggest it later on.
document.addEventListener('submit', ({ target }) => {
  for (const button of target.querySelectorAll('[data-show-password]')) show(button, false)
})
