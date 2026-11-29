import axios from 'axios'

const api = axios.create({
  baseURL: 'https://localhost:7021/api',
})

// Aynı anda sadece TEK refresh isteği çalışsın.
let refreshPromise: Promise<string> | null = null

const tokenlariTemizle = () => {
  localStorage.removeItem('accessToken')
  localStorage.removeItem('refreshToken')
  localStorage.removeItem('kullaniciId')
  localStorage.removeItem('adSoyad')
  localStorage.removeItem('eposta')
}

api.interceptors.request.use(
  (config) => {
    const token =
      localStorage.getItem('accessToken')

    if (token) {
      config.headers.Authorization =
        `Bearer ${token}`
    }

    return config
  },
  (error) => {
    return Promise.reject(error)
  },
)

api.interceptors.response.use(
  (response) => response,

  async (error) => {
    const originalRequest =
      error.config as any

    if (
      error.response?.status !== 401 ||
      originalRequest?._retry
    ) {
      return Promise.reject(error)
    }

    originalRequest._retry = true

    const refreshToken =
      localStorage.getItem('refreshToken')

    if (!refreshToken) {
      tokenlariTemizle()
      window.location.reload()

      return Promise.reject(error)
    }

    try {
      // Başka bir request zaten refresh yapıyorsa
      // yeni refresh başlatma; onu bekle.
      if (!refreshPromise) {
        refreshPromise = axios
          .post(
            'https://localhost:7021/api/Auth/refresh',
            {
              refreshToken,
            },
          )
          .then((response) => {
            const yeniAccessToken =
              response.data.token

            const yeniRefreshToken =
              response.data.refreshToken

            localStorage.setItem(
              'accessToken',
              yeniAccessToken,
            )

            localStorage.setItem(
              'refreshToken',
              yeniRefreshToken,
            )

            if (response.data.kullaniciId) {
              localStorage.setItem(
                'kullaniciId',
                response.data.kullaniciId,
              )
            }

            if (response.data.adSoyad) {
              localStorage.setItem(
                'adSoyad',
                response.data.adSoyad,
              )
            }

            if (response.data.eposta) {
              localStorage.setItem(
                'eposta',
                response.data.eposta,
              )
            }

            return yeniAccessToken
          })
          .finally(() => {
            refreshPromise = null
          })
      }

      const yeniToken =
        await refreshPromise

      originalRequest.headers =
        originalRequest.headers ?? {}

      originalRequest.headers.Authorization =
        `Bearer ${yeniToken}`

      return api(originalRequest)
    } catch (refreshError) {
      tokenlariTemizle()

      window.location.reload()

      return Promise.reject(
        refreshError,
      )
    }
  },
)

export default api