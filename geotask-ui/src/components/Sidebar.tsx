import {
  Box,
  Button,
  Divider,
  Drawer,
  Typography,
} from '@mui/material'

import LocationOnRoundedIcon from '@mui/icons-material/LocationOnRounded'
import DashboardRoundedIcon from '@mui/icons-material/DashboardRounded'
import AssignmentRoundedIcon from '@mui/icons-material/AssignmentRounded'
import NotificationsRoundedIcon from '@mui/icons-material/NotificationsRounded'
import LogoutRoundedIcon from '@mui/icons-material/LogoutRounded'

type SidebarProps = {
  aktifSayfa: string
  sayfaDegistir: (sayfa: string) => void
  cikisYap: () => void

  mobilMi?: boolean
  mobilAcik?: boolean
  mobilKapat?: () => void
}

function Sidebar({
  aktifSayfa,
  sayfaDegistir,
  cikisYap,
  mobilMi = false,
  mobilAcik = false,
  mobilKapat,
}: SidebarProps) {
  const menuStili = (sayfa: string) => ({
    justifyContent: 'flex-start',
    color:
      aktifSayfa === sayfa
        ? 'white'
        : '#d1d5db',

    backgroundColor:
      aktifSayfa === sayfa
        ? '#374151'
        : 'transparent',

    textTransform: 'none' as const,
    borderRadius: 2,
    px: 2,
    py: 1.3,
    mb: 1,

    '&:hover': {
      backgroundColor: '#374151',
      color: 'white',
    },
  })

  const sayfaSec = (sayfa: string) => {
    sayfaDegistir(sayfa)

    if (mobilMi && mobilKapat) {
      mobilKapat()
    }
  }

  const sidebarIcerigi = (
    <Box
      sx={{
        width: 250,
        height: '100%',
        backgroundColor: '#111827',
        color: 'white',
        p: 3,
        display: 'flex',
        flexDirection: 'column',
        boxSizing: 'border-box',
      }}
    >
      <Box
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 1.5,
          mb: 4,
        }}
      >
        <Box
          sx={{
            width: 42,
            height: 42,
            backgroundColor: '#4f46e5',
            borderRadius: 2,
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
          }}
        >
          <LocationOnRoundedIcon />
        </Box>

        <Typography
          sx={{
            fontSize: 22,
            fontWeight: 700,
          }}
        >
          GeoTask
        </Typography>
      </Box>

      <Button
        onClick={() =>
          sayfaSec('dashboard')
        }
        startIcon={
          <DashboardRoundedIcon />
        }
        sx={menuStili('dashboard')}
      >
        Dashboard
      </Button>

      <Button
        onClick={() =>
          sayfaSec('gorevler')
        }
        startIcon={
          <AssignmentRoundedIcon />
        }
        sx={menuStili('gorevler')}
      >
        Görevler
      </Button>

      <Button
        onClick={() =>
          sayfaSec('konum')
        }
        startIcon={
          <LocationOnRoundedIcon />
        }
        sx={menuStili('konum')}
      >
        Konum Kontrol
      </Button>

      <Button
        onClick={() =>
          sayfaSec('bildirimler')
        }
        startIcon={
          <NotificationsRoundedIcon />
        }
        sx={menuStili('bildirimler')}
      >
        Bildirimler
      </Button>

      <Box sx={{ flexGrow: 1 }} />

      <Divider
        sx={{
          borderColor: '#374151',
          mb: 2,
        }}
      />

      <Button
        startIcon={<LogoutRoundedIcon />}
        onClick={cikisYap}
        sx={{
          justifyContent: 'flex-start',
          color: '#fca5a5',
          textTransform: 'none',
        }}
      >
        Çıkış Yap
      </Button>
    </Box>
  )

  if (mobilMi) {
    return (
      <Drawer
        open={mobilAcik}
        onClose={mobilKapat}
        ModalProps={{
          keepMounted: true,
        }}
        sx={{
          '& .MuiDrawer-paper': {
            width: 250,
            border: 0,
          },
        }}
      >
        {sidebarIcerigi}
      </Drawer>
    )
  }

  return (
    <Box
      sx={{
        width: 250,
        height: '100vh',
        position: 'sticky',
        top: 0,
        flexShrink: 0,
      }}
    >
      {sidebarIcerigi}
    </Box>
  )
}

export default Sidebar