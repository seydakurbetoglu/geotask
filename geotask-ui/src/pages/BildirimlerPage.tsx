import {
  Box,
  Button,
  Chip,
  Paper,
  Typography,
} from '@mui/material'

import api from '../api/api'

import type { Bildirim } from '../types/bildirim'

type BildirimlerPageProps = {
  bildirimler: Bildirim[]

  setBildirimler: React.Dispatch<
    React.SetStateAction<Bildirim[]>
  >

  bildirimSonrasiYenile: () => Promise<void>
}

function BildirimlerPage({
  bildirimler,
  setBildirimler,
  bildirimSonrasiYenile,
}: BildirimlerPageProps) {
  const durumBilgisi = (durum: number) => {
    switch (durum) {
      case 0:
        return {
          yazi: 'Gönderildi',
          renk: 'primary' as const,
        }

      case 1:
        return {
          yazi: 'Görüldü',
          renk: 'warning' as const,
        }

      case 2:
        return {
          yazi: 'Onaylandı',
          renk: 'success' as const,
        }

      case 3:
        return {
          yazi: 'Reddedildi',
          renk: 'error' as const,
        }

      default:
        return {
          yazi: 'Bilinmiyor',
          renk: 'default' as const,
        }
    }
  }

  const gorulduYap = async (
    bildirim: Bildirim,
  ) => {
    try {
      await api.put(
        `/Bildirim/${bildirim.id}/goruldu`,
      )

      setBildirimler((onceki) =>
        onceki.map((item) =>
          item.id === bildirim.id
            ? {
                ...item,
                okunduMu: true,
                durum:
                  item.durum === 0
                    ? 1
                    : item.durum,
              }
            : item,
        ),
      )
    } catch (error) {
      console.error(
        'Bildirim güncellenemedi:',
        error,
      )
    }
  }

  const onayla = async (id: string) => {
    try {
      await api.put(
        `/Bildirim/${id}/onayla`,
      )

      await bildirimSonrasiYenile()
    } catch (error) {
      console.error(
        'Bildirim onaylanamadı:',
        error,
      )
    }
  }

  const reddet = async (id: string) => {
    try {
      await api.put(
        `/Bildirim/${id}/reddet`,
      )

      await bildirimSonrasiYenile()
    } catch (error) {
      console.error(
        'Bildirim reddedilemedi:',
        error,
      )
    }
  }

  return (
    <Box>
      <Typography
        variant="h4"
        sx={{
          fontWeight: 700,
          mb: 1,
        }}
      >
        Bildirimler
      </Typography>

      <Typography
        color="text.secondary"
        sx={{ mb: 4 }}
      >
        Konum eşleşmeleri sonucunda oluşan bildirimlerini buradan
        yönetebilirsin.
      </Typography>

      {bildirimler.length === 0 ? (
        <Paper
          elevation={0}
          sx={{
            p: 4,
            borderRadius: 3,
            border: '1px solid #e5e7eb',
          }}
        >
          <Typography color="text.secondary">
            Henüz bildirim bulunmuyor.
          </Typography>
        </Paper>
      ) : (
        <Box
          sx={{
            display: 'flex',
            flexDirection: 'column',
            gap: 2,
          }}
        >
          {bildirimler.map((bildirim) => {
            const durum =
              durumBilgisi(bildirim.durum)

            return (
              <Paper
                key={bildirim.id}
                elevation={0}
                sx={{
                  p: 3,
                  borderRadius: 3,
                  border:
                    '1px solid #e5e7eb',
                }}
              >
                <Box
                  sx={{
                    display: 'flex',
                    justifyContent:
                      'space-between',
                    gap: 2,
                  }}
                >
                  <Box>
                    <Typography
                      sx={{
                        fontWeight: 700,
                        fontSize: 17,
                        mb: 1,
                      }}
                    >
                      {bildirim.mesaj}
                    </Typography>

                    <Typography
                      color="text.secondary"
                      sx={{
                        fontSize: 14,
                        mb: 2,
                      }}
                    >
                      {new Date(
                        bildirim.olusturmaTarihi,
                      ).toLocaleString(
                        'tr-TR',
                      )}
                    </Typography>

                    <Chip
                      label={durum.yazi}
                      color={durum.renk}
                      size="small"
                    />
                  </Box>

                  <Box
                    sx={{
                      display: 'flex',
                      gap: 1,
                      alignItems: 'center',
                      flexWrap: 'wrap',
                    }}
                  >
                    {!bildirim.okunduMu && (
                      <Button
                        size="small"
                        variant="outlined"
                        onClick={() =>
                          gorulduYap(
                            bildirim,
                          )
                        }
                      >
                        Görüldü
                      </Button>
                    )}

                    {(bildirim.durum === 0 ||
                      bildirim.durum === 1) && (
                      <>
                        <Button
                          size="small"
                          variant="contained"
                          color="success"
                          onClick={() =>
                            onayla(
                              bildirim.id,
                            )
                          }
                          sx={{
                            textTransform:
                              'none',
                          }}
                        >
                          Onayla
                        </Button>

                        <Button
                          size="small"
                          variant="outlined"
                          color="error"
                          onClick={() =>
                            reddet(
                              bildirim.id,
                            )
                          }
                          sx={{
                            textTransform:
                              'none',
                          }}
                        >
                          Şimdi Değil
                        </Button>
                      </>
                    )}
                  </Box>
                </Box>
              </Paper>
            )
          })}
        </Box>
      )}
    </Box>
  )
}

export default BildirimlerPage