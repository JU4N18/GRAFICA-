# Audios del Proyecto - Lost World Oficial

## Estructura de Carpetas

```
Assets/Audio/
├── Music/
│   ├── tunetank-medieval-happy-music-412790.mp3
│   └── watermelon_beats-medieval-folk-music-505203.mp3
├── SFX/
│   ├── escudo.mp3
│   ├── CAMINANDO.mp3
│   ├── CAMINANDO PASTO.mp3
│   └── OOOO.mp3
└── (Otros archivos multimedia)
```

## Audios Disponibles

### Música (Music/)

| Archivo | Descripción | Uso |
|---------|-------------|-----|
| `tunetank-medieval-happy-music-412790.mp3` | Música medieval feliz | Música de fondo exploración |
| `watermelon_beats-medieval-folk-music-505203.mp3` | Música medieval folclórica | Música de fondo batalla |

### Efectos de Sonido (SFX/)

| Archivo | Descripción | Uso |
|---------|-------------|-----|
| `escudo.mp3` | Sonido de escudo | Al bloquear ataques |
| `CAMINANDO.mp3` | Pasos en piso duro | Cuando el jugador camina |
| `CAMINANDO PASTO.mp3` | Pasos en pasto | Cuando el jugador camina en hierba |
| `OOOO.mp3` | Sonido vocal | Efectos de voz/grito |

## Cómo Usar en el AudioManager

1. En Unity, selecciona el GameObject con el componente `AudioManager`
2. En el Inspector, asigna los AudioClips a los campos correspondientes:
   - `Background Music` → Una de las musicas
   - `Shield Sound` → escudo.mp3
   - `Footsteps Sound` → CAMINANDO.mp3
   - `Footsteps Grass Sound` → CAMINANDO PASTO.mp3
   - etc.

3. En tus scripts, usa:
   ```csharp
   AudioManager.Instance.PlaySound(AudioManager.Instance.shieldSound);
   AudioManager.Instance.PlayEnemyDeath();
   ```

---

**Fecha**: 30 de Abril de 2026
**Proyecto**: Lost World Oficial
