import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import { VAutocomplete, VSelect } from 'vuetify/components'
import { aliases, mdi } from 'vuetify/iconsets/mdi-svg'

const dropdown = { variant: 'outlined', density: 'compact', color: 'primary', hideDetails: true }

export default createVuetify({
  components: { VAutocomplete, VSelect },
  icons: { defaultSet: 'mdi', aliases, sets: { mdi } },
  theme: {
    defaultTheme: 'light',
    themes: { light: { colors: { primary: '#045439' } } },
  },
  defaults: { VAutocomplete: dropdown, VSelect: dropdown },
})
