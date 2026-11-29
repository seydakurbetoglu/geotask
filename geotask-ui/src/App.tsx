import {
  useEffect,
  useState,
} from 'react'

import {
  AppBar,
  Box,
  CircularProgress,
  IconButton,
  Toolbar,
  Typography,
  useMediaQuery,
  useTheme,
} from '@mui/material'

import MenuRoundedIcon from '@mui/icons-material/MenuRounded'
import LocationOnRoundedIcon from '@mui/icons-material/LocationOnRounded'

import api from './api/api'

import Sidebar from './components/Sidebar'
import LoginPage from './pages/LoginPage'
import DashboardPage from './pages/DashboardPage'
import GorevlerPage from './pages/GorevlerPage'
import KonumKontrolPage from './pages/KonumKontrolPage'
import BildirimlerPage from './pages/BildirimlerPage'
import RegisterPage from './pages/RegisterPage'

import type { Gorev } from './types/gorev'
import type { Bildirim } from './types/bildirim'

type Sayfa =
  | 'dashboard'
  | 'gorevler'
  | 'konum'
  | 'bildirimler'

function App() {
  const [girisYapildi, setGirisYapildi] =
    useState(
      Boolean(
        localStorage.getItem('accessToken'),
      ),
    )

  const [mobilMenuAcik, setMobilMenuAcik] =
    useState(false)

  const theme = useTheme()

  const mobilMi = useMediaQuery(
    theme.breakpoints.down('md'),
  )

  const [aktifSayfa, setAktifSayfa] =
    useState<Sayfa>('dashboard')

  const [gorevler, setGorevler] =
    useState<Gorev[]>([])

  const [bildirimler, setBildirimler] =
    useState<Bildirim[]>([])

  const [verilerYukleniyor, setVerilerYukleniyor] =
    useState(false)

  const [authSayfasi, setAuthSayfasi] =
    useState<'login' | 'register'>('login')

  const verileriGetir = async () => {
    try {
      setVerilerYukleniyor(true)

      const [
        gorevResponse,
        bildirimResponse,
      ] = await Promise.all([
        api.get<Gorev[]>('/Gorev'),
        api.get<Bildirim[]>('/Bildirim'),
      ])

      setGorevler(gorevResponse.data)

      setBildirimler(
        bildirimResponse.data,
      )
    } catch (error) {
      console.error(
        'Veriler alınamadı:',
        error,
      )
    } finally {
      setVerilerYukleniyor(false)
    }
  }

  useEffect(() => {
    if (!girisYapildi) {
      return
    }

    verileriGetir()
  }, [girisYapildi])

  const cikisYap = () => {
    localStorage.clear()

    setGirisYapildi(false)
    setGorevler([])
    setBildirimler([])
    setAktifSayfa('dashboard')
    setAuthSayfasi('login')
  }

  if (!girisYapildi) {
    if (authSayfasi === 'register') {
      return (
        <RegisterPage
          girisSayfasinaDon={() =>
            setAuthSayfasi('login')
          }
          kayitBasarili={() => {
            setGirisYapildi(true)
            setAktifSayfa('dashboard')
          }}
        />
      )
    }

    return (
      <LoginPage
        girisBasarili={() => {
          setGirisYapildi(true)
          setAktifSayfa('dashboard')
        }}
        kayitSayfasinaGit={() =>
          setAuthSayfasi('register')
        }
      />
    )
  }

  if (verilerYukleniyor) {
    return (
      <Box
        sx={{
          minHeight: '100vh',
          display: 'flex',
          flexDirection: 'column',
          alignItems: 'center',
          justifyContent: 'center',
          backgroundColor: '#f5f7fb',
          gap: 2,
        }}
      >
        <CircularProgress />

        <Typography color="text.secondary">
          GeoTask yükleniyor...
        </Typography>
      </Box>
    )
  }

  return (
    <Box
      sx={{
        minHeight: '100vh',
        display: 'flex',
        backgroundColor: '#f5f7fb',
      }}
    >
      <Sidebar
        aktifSayfa={aktifSayfa}
        sayfaDegistir={(sayfa) =>
          setAktifSayfa(sayfa as Sayfa)
        }
        cikisYap={cikisYap}
        mobilMi={mobilMi}
        mobilAcik={mobilMenuAcik}
        mobilKapat={() =>
          setMobilMenuAcik(false)
        }
      />

      {mobilMi && (
        <AppBar
          position="fixed"
          elevation={0}
          sx={{
            backgroundColor: '#111827',
          }}
        >
          <Toolbar>
            <IconButton
              color="inherit"
              edge="start"
              onClick={() =>
                setMobilMenuAcik(true)
              }
              sx={{ mr: 2 }}
            >
              <MenuRoundedIcon />
            </IconButton>

            <LocationOnRoundedIcon
              sx={{ mr: 1 }}
            />

            <Typography
              sx={{
                fontWeight: 700,
                fontSize: 20,
              }}
            >
              GeoTask
            </Typography>
          </Toolbar>
        </AppBar>
      )}

      <Box
        sx={{
          flexGrow: 1,
          minWidth: 0,

          p: {
            xs: 2,
            sm: 3,
            md: 4,
          },

          pt: {
            xs: 10,
            md: 4,
          },
        }}
      >
        {aktifSayfa === 'dashboard' && (
          <DashboardPage
            gorevler={gorevler}
            bildirimler={bildirimler}
            setGorevler={setGorevler}
          />
        )}

        {aktifSayfa === 'gorevler' && (
          <GorevlerPage
            gorevler={gorevler}
            setGorevler={setGorevler}
          />
        )}

        {aktifSayfa === 'konum' && (
          <KonumKontrolPage
            kontrolSonrasiYenile={verileriGetir}
          />
        )}

        {aktifSayfa === 'bildirimler' && (
          <BildirimlerPage
            bildirimler={bildirimler}
            setBildirimler={setBildirimler}
            bildirimSonrasiYenile={verileriGetir}
          />
        )}
      </Box>
    </Box>
  )
}

export default App