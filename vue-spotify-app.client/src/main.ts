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
  const authStore = useAuthStore();

  const code = to.query.code?.toString();
  if (code) {
    authStore.setLoggedIn(null);
    Loading.show({
      message: 'Logging in...',
    });

    try {
      await axios.get(`/api/auth/callback?code=${code}&state=a&redirectpath=${authStore.redirectPath}`);

      //Gets profile
      const response = await axios.get('/api/auth/me');

      authStore.setUserName(response.data.displayName);
      authStore.setAvatar(response.data.profileImageLink);      
    

      title.value = to.meta.title as string || 'Vue Spotify App';
      router.replace(authStore.redirectPath);
    }
    catch (ex) {

      const error = ex as AxiosError;
      authStore.setLoggedIn(error.response?.status || 500);
    }
    finally {
      Loading.hide();
    }


  }
  else{
    await checkIfLoggedIn();
    title.value = to.meta.title as string || 'Vue Spotify App';
  }

  }
);

async function checkIfLoggedIn(){
  const authStore = useAuthStore();

  try{
    const response = await axios.get('/api/auth/isloggedin');
    if(response.data === true){
      if(authStore.loggedIn !== "200"){
        const profileResponse = await axios.get('/api/auth/me');
        authStore.setUserName(profileResponse.data.displayName);
        authStore.setAvatar(profileResponse.data.profileImageLink);
        authStore.setLoggedIn(200);
      }
    }
    
    else {
      authStore.setLoggedIn(401);
      authStore.setUserName("");
      authStore.setAvatar("");
    }
  }
  catch (ex) {
    const error = ex as AxiosError;
    console.log(error.response?.data);
    authStore.setLoggedIn(error.response?.status || 500);
  }
}
