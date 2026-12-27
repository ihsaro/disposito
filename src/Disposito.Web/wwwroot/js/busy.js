// Disables the buttons of a form from the moment it is sent until the server is done with it.
// Listens to the whole document, as the page is updated in place while navigating.
import { showToast } from './toast.js'

let focused

const release = () => {
  for (const form of document.querySelectorAll('form[aria-busy]')) form.removeAttribute('aria-busy')

  // Updating the page in place has already brought back the ones it went through.
  for (const button of document.querySelectorAll('button[data-busy]')) {
    button.disabled = false
    delete button.dataset.busy
  }

  // Disabling a button takes the focus away, so it is given back unless something else has it by now.
  if (document.activeElement === document.body) focused?.focus({ preventScroll: true })
  focused = null

  document.dispatchEvent(new Event('released'))
}

// Saving a file leaves the page as it is, so the message is all that tells when it starts.
const waitForDownload = form => {
  const timer = setInterval(() => {
    if (showToast()) release()
    if (!form.ariaBusy) clearInterval(timer)
  }, 200)
}

// Comes before anything else that listens, for a form to be sent once even if clicked again before its
// buttons are disabled.
window.addEventListener('submit', event => {
  if (!event.target.ariaBusy) return

  event.preventDefault()
  event.stopImmediatePropagation()
}, true)

// Not reached by forms that aren't filled in correctly.
document.addEventListener('submit', ({ submitter, target: form }) => {
  form.ariaBusy = 'true'
  focused = document.activeElement

  // The value of the button that was clicked is still to be read, which skips disabled ones.
  setTimeout(() => {
    for (const button of form.elements) {
      if (!button.matches('button:enabled')) continue

      // The style sheet shows a spinner in the one that was clicked.
      button.dataset.busy = button === submitter ? 'clicked' : ''
      button.disabled = true
    }
  })

  if ('download' in form.dataset) waitForDownload(form)
})

Blazor.addEventListener('enhancednavigationend', release)

// Going back to a page shows it as it was left.
window.addEventListener('pagehide', release)

// The server can't be reached while updating the page in place.
window.addEventListener('unhandledrejection', release)

// The user stopped waiting, which older versions of Safari don't tell.
window.navigation?.addEventListener('navigateerror', release)
