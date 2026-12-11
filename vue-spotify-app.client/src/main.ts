import { createApp } from 'vue'
import { createPinia } from 'pinia'
import {Quasar, Loading, Dialog, Notify} from 'quasar'
import quasarLang from "quasar/lang/en-GB"

import '@quasar/extras/material-icons/material-icons.css'

import 'quasar/src/css/index.sass'

import App from './App.vue'
import router from './router'
import { useAuthStore } from './stores/authStore'
import { useTitle } from '@vueuse/core'
import axios, { AxiosError } from 'axios'

const title = useTitle();

const app = createApp(App);

app.use(createPinia())
app.use(router)
app.use(Quasar, {
  plugins: {
    Dialog,
    Loading,
    Notify
  },
  lang: quasarLang
});

app.mount('#app');

router.beforeEach(async (to) => {
  const authStore = useAuthStore()

  const code = to.query.code?.toString()
  if (code) {
    authStore.setLoggedIn(null);
    try {
      await axios.get(`/api/auth/callback?code=${code}&state=a&redirectpath=${authStore.redirectPath}`);

      //Gets profile
      await checkIfLoggedIn(true);

      title.value = to.meta.title as string || 'Vue Spotify App';
      router.replace(authStore.redirectPath);
    }
    catch (ex) {

      if(await checkIfLoggedIn(false)){
        title.value = to.meta.title as string || 'Vue Spotify App';
        router.replace(to.fullPath);
      }
      else{
        const error = ex as AxiosError;
        authStore.setLoggedIn(error.response?.status || 500);
      }
    }


  }
  else{
    await checkIfLoggedIn(false);
    title.value = to.meta.title as string || 'Vue Spotify App';
  }

  }
);

async function checkIfLoggedIn(loggingIn: boolean): Promise<boolean> {
  const authStore = useAuthStore();

  try{
    const response = await axios.get('/api/auth/me');

    if(loggingIn){
      authStore.setUserName(response.data.displayName);
      authStore.setAvatar(response.data.profileImageLink);

      authStore.setLoggedIn(response.status);
    }

    return response.status === 200;
  }
  catch (ex) {
    const error = ex as AxiosError;
    authStore.setLoggedIn(error.response?.status || 500);
    return false;
  }
}
