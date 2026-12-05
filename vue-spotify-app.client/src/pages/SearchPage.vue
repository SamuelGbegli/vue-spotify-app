<template>
  <div class="q-gutter-md q-pa-md">
    <div class="text-h4">
      Search
    </div>
  <div>
    <QForm @submit.prevent="submitForm" style="max-width: 600px">
      <QCard class="q-pa-md">
        <QCardSection>
          <QInput v-model="searchDto.query" label="Search query" dense/>
        </QCardSection>
        <QSlideTransition>
          <div v-if="showAdvancedSearch">
            <QCardSection>
            <QSelect
              multiple
              :options="itemTypes"
              option-value="value"
              option-label="label"
              use-chips
              v-model="selectedItemTypes"
              label="Item type"
              dense
              options-dense
              >
            </QSelect>
              <QInput v-model="searchDto.track" label="Track name" dense/>
              <QInput v-model="searchDto.artist" label="Artist name" dense />
              <QInput v-model="searchDto.album" label="Album name" dense/>
              <QInput v-model="searchDto.year" label="Year range" dense/>
              <QInput v-model="searchDto.genre" label="Genre" dense/>
              <QInput v-model="searchDto.ISRC" label="ISRC" dense/>
              <QInput v-model="searchDto.UPC" label="UPC" dense/>
              <div class="row">
                <QCheckbox v-model="searchDto.newAlbums" label="New albums only"/>
                <QCheckbox v-model="searchDto.hipsterAlbums" label="Hipster albums only"/>
              </div>
            </QCardSection>
          </div>
        </QSlideTransition>
        <QCardActions>
          <QBtn flat label="Advanced search" :icon-right="showAdvancedSearch ? 'keyboard_arrow_up' : 'keyboard_arrow_down'" @click="showAdvancedSearch = !showAdvancedSearch" />
          <QSpace />
          <QBtn flat label="Clear" @click="searchDto = new SearchDTO()" :disable="statusCode === null" />
          <QBtn type="submit" label="Search" color="primary" :loading="statusCode === null" />
        </QCardActions>
      </QCard>
    </QForm>
  </div>
  <div>
    <QTabs v-model="selectedTab" inline-labels>
      <QTab v-for="itemType in itemTypes" :disable="!foundItems.get(itemType.value) || foundItems.get(itemType.value)?.totalItems === 0" :key="itemType.value" :name="itemType.value" :label="itemType.label">
        <QBadge floating color="primary" v-if="foundItems.has(itemType.value)">
          {{ foundItems.get(itemType.value)?.totalItems || 0 }}
        </QBadge>
      </QTab>
    </QTabs>
    <QTabPanels v-model="selectedTab">
      <QTabPanel v-for="item in foundItems" :name="item[0]"">
        <div>
          <QList>
          <SearchItemPreview v-for="element in item[1].items" :item="element" :type="item[0]"/>
        </QList>
        <div class="row">
          <QSpace/>
          <QPagination
            input
            v-model="itemPagination.get(item[0]).page"
            :max="Math.ceil(itemPagination.get(item[0]).numberOfItems / maxItemSize)"
            @update:model-value="changePage(item[1])"
            />
        </div>
        </div>
        <QInnerLoading :showing="itemPagination.get(item[0])?.statusCode === null">
          <div class="row items-center justify-center" style="height: 200px;">
        <q-spinner-dots size="50px" color="green" />
      </div>
    </QInnerLoading>
      </QTabPanel>
    </QTabPanels>
  </div>
  </div>
</template>

<script setup lang="ts">
  import SearchDTO from '@/classes/searchDTO';
import SearchItemPagination from '@/classes/searchItemPagination';
  import type SearchResultViewModel from '@/classes/searchResultViewModel';
  import TrackViewModel from '@/classes/trackViewModel';
  import SearchItemPreview from '@/components/SearchItemPreview.vue';
  import axios, { AxiosError } from 'axios';
  import { computed, onBeforeMount, ref } from 'vue';


  const searchDto = ref<SearchDTO>(new SearchDTO());
  const tracks = ref<TrackViewModel[]>([]);
  const foundItems = ref<Map<string, SearchResultViewModel>>(new Map<string, SearchResultViewModel>());
  const itemPagination = ref<Map<string, SearchItemPagination>>(new Map<string, SearchItemPagination>());

  const showAdvancedSearch = ref(false);

  const maxItemSize = ref(10);

  const statusCode = ref<number | null>(0);


const itemTypes = [
  { label: 'Tracks', value: 'track', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Albums', value: 'album', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Artists', value: 'artist', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Playlists', value: 'playlist', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Audiobooks', value: 'audiobook', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Shows', value: 'show', page: 1, rowsPerPage: 10, rowsNumber: 0 },
  { label: 'Episodes', value: 'episode', page: 1, rowsPerPage: 10, rowsNumber: 0 }
];



  const selectedItemTypes = ref<{label: string, value: string}[]>([]);

  const selectedTab = ref("track");

  const pagination = ref({
    page: 1,
    rowsPerPage: 10,
    rowsNumber: 0
  });

  onBeforeMount(() => {
    itemTypes.forEach(element => {
      itemPagination.value?.set(element.value, new SearchItemPagination());
    });
  });

  async function submitForm() {
    searchDto.value.offset = 0;
    searchDto.value.itemTypes = selectedItemTypes.value.map(x => x.value);

    statusCode.value = null;
    try{
      const response = await axios.post("/api/search", searchDto.value, {
      headers: {
        "Content-Type": "application/json",
        "Accept": "application/json"
      }
    });
    foundItems.value = new Map<string, SearchResultViewModel>();


    response.data.forEach(element => {

      foundItems.value.set(element.itemType, element as SearchResultViewModel);
      itemPagination.value.get(element.itemType).page = 1;
      itemPagination.value.get(element.itemType).numberOfItems = element.totalItems;
      itemPagination.value.get(element.itemType).statusCode = response.status;
    });

    statusCode.value = response.status;
    }
    catch(error){
      console.log(error as AxiosError);
      statusCode.value = (error as AxiosError).response?.status || 500;
      //alert("An error occurred while searching. Please try again.");
    }
  }

  async function changePage(props: SearchResultViewModel) {

    console.log(props);
    
    const pagination = itemPagination.value.get(props.itemType);
    const newDTO = searchDto.value.getNewPageDTO(props.itemType, (pagination.page - 1) * maxItemSize.value);
    pagination.statusCode = null;

    try{
      const response = await axios.post("/api/search", newDTO, {
      headers: {
        "Content-Type": "application/json",
        "Accept": "application/json"
      }
    });
    

    const element = response.data.filter(x => x.itemType = props.itemType)[0];

      foundItems.value.set(element.itemType, element as SearchResultViewModel);
      pagination.numberOfItems = element.totalItems;
      pagination.statusCode = response.status;
  


    }
    catch(error){
      console.log(error as AxiosError);
      pagination.statusCode = (error as AxiosError).response?.status || 500;
      //alert("An error occurred while searching. Please try again.");
    }
  }

</script>
