<!-- Page shows all tracks in the user's Liked Songs library. -->

<template>
  <div class="q-pa-md q-gutter-md">
    <div class="text-h4">Liked Songs</div>
<TrackListNew/>
  </div>
</template>
<script setup lang="ts">
import TrackList from '@/components/TrackList.vue'
import TrackListNew from '@/components/TrackListNew.vue';
</script>
