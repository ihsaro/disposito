// Tells that an operation succeeded, which the server says with a cookie. Most operations end by opening
// a page while downloads don't open any, and a cookie reaches the browser either way.
import { Toast } from '../lib/bootstrap/dist/js/bootstrap.bundle.min.js'

const cookieName = 'disposito-toast'

// Returns whether there was something to show.
export const showToast = () => {
  const cookie = document.cookie.split('; ').find(x => x.startsWith(`${cookieName}=`))
  if (!cookie) return false

  document.cookie = `${cookieName}=; path=/; max-age=0`

  const toast = document.querySelector('.toast')
  toast.querySelector('.toast-body').textContent = decodeURIComponent(cookie.slice(cookieName.length + 1))
  Toast.getOrCreateInstance(toast).show()

  return true
}

Blazor.addEventListener('enhancedload', showToast)
showToast()
