import { useState } from 'react'

import {
  Alert,
  Box,
  Button,
  CircularProgress,
  Paper,
  TextField,
  Typography,
} from '@mui/material'

import LocationOnRoundedIcon from '@mui/icons-material/LocationOnRounded'

import api from '../api/api'
import type { LoginResponse } from '../types/auth'

type LoginPageProps = {
  girisBasarili: () => void
  kayitSayfasinaGit: () => void
}

function LoginPage({
  girisBasarili,
  kayitSayfasinaGit,
}: LoginPageProps) {
  const [eposta, setEposta] = useState('')
  const [sifre, setSifre] = useState('')
  const [yukleniyor, setYukleniyor] = useState(false)
  const [hata, setHata] = useState('')

  const girisYap = async () => {
    if (!eposta.trim() || !sifre.trim()) {
      setHata('E-posta ve şifre alanlarını doldur.')
      return
    }

    try {
      setYukleniyor(true)
      setHata('')

      const response =
        await api.post<LoginResponse>('/Auth/giris', {
          eposta,
          sifre,
        })

      localStorage.setItem(
        'accessToken',
        response.data.token,
      )

      localStorage.setItem(
        'refreshToken',
        response.data.refreshToken,
      )

      localStorage.setItem(
        'kullaniciId',
        response.data.kullaniciId,
      )

      localStorage.setItem(
        'adSoyad',
        response.data.adSoyad,
      )

      localStorage.setItem(
        'eposta',
        response.data.eposta,
      )

      girisBasarili()
    } catch (error: any) {
      const mesaj =
        error.response?.data?.mesaj ??
        'Giriş sırasında bir hata oluştu.'

      setHata(mesaj)
    } finally {
      setYukleniyor(false)
    }
  }

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        background:
          'linear-gradient(135deg, #eef2ff 0%, #f8fafc 100%)',
        p: 2,
      }}
    >
      <Paper
        elevation={0}
        sx={{
          width: '100%',
          maxWidth: 430,
          p: 5,
          borderRadius: 4,
          border: '1px solid #e5e7eb',
          boxShadow: '0 20px 50px rgba(15, 23, 42, 0.08)',
        }}
      >
        <Box
          sx={{
            display: 'flex',
            justifyContent: 'center',
            mb: 2,
          }}
        >
          <Box
            sx={{
              width: 58,
              height: 58,
              borderRadius: 3,
              backgroundColor: '#4f46e5',
              display: 'flex',
              alignItems: 'center',
              justifyContent: 'center',
            }}
          >
            <LocationOnRoundedIcon
              sx={{
                color: 'white',
                fontSize: 34,
              }}
            />
          </Box>
        </Box>

        <Typography
          variant="h4"
          sx={{
            fontWeight: 700,
            textAlign: 'center',
            mb: 1,
          }}
        >
          GeoTask
        </Typography>

        <Typography
          color="text.secondary"
          sx={{
            textAlign: 'center',
            mb: 4,
          }}
        >
          Akıllı konum tabanlı görev hatırlatıcı
        </Typography>

        {hata && (
          <Alert
            severity="error"
            sx={{ mb: 2 }}
          >
            {hata}
          </Alert>
        )}

        <TextField
          fullWidth
          label="E-posta"
          type="email"
          margin="normal"
          value={eposta}
          onChange={(e) =>
            setEposta(e.target.value)
          }
        />

        <TextField
          fullWidth
          label="Şifre"
          type="password"
          margin="normal"
          value={sifre}
          onChange={(e) =>
            setSifre(e.target.value)
          }
        />

        <Button
          fullWidth
          variant="contained"
          size="large"
          onClick={girisYap}
          disabled={yukleniyor}
          sx={{
            mt: 3,
            py: 1.4,
            textTransform: 'none',
            fontWeight: 600,
            borderRadius: 2,
          }}
        >
          {yukleniyor ? (
            <CircularProgress
              size={24}
              color="inherit"
            />
          ) : (
            'Giriş Yap'
          )}
        </Button>
        <Typography
  color="text.secondary"
  sx={{
    textAlign: 'center',
    mt: 3,
  }}
>
  Hesabın yok mu?{' '}
  <Box
    component="span"
    onClick={kayitSayfasinaGit}
    sx={{
      color: '#4f46e5',
      fontWeight: 600,
      cursor: 'pointer',
    }}
  >
    Kayıt Ol
  </Box>
</Typography>
      </Paper>
    </Box>
  )
}

export default LoginPage