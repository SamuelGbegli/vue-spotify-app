<template>
    <div class="q-pa-md q-gutter-md">
        <div class="text-h4">Export</div>
        <QTabs v-model="selectedTab" inline-labels>
            <QTab name="list" label="Track lists"/>
            <QTab name="id" label="Tracks by ID"/>
        </QTabs>
        <QTabPanels v-model="selectedTab">
            <QTabPanel name="list">
                <QTable
                    style="height: 85vh"
                    :rows="lists"
                    :columns="columns"
                    row-key="id"
                    selection="multiple"
                    v-model:selected="selectedLists"
                    wrap-cells
                    :loading="statusCode === null"
                    :rows-per-page-options="[0]">
                <template v-slot:top>
                    <div class="row">
                        <QSpace/>
                        <QBtn label="Export" :disable="selectedLists < 1" @click="exportLists()"/>
                    </div>
                </template>
          </QTable>
            </QTabPanel>
            <QTabPanel name="id">
                <QForm @submit.prevent="getTracksByID">
                <QCardSection>
                    <div class="text">Enter the IDs of any tracks to export as a spreadsheet. Accepted formats include "open.spotify.com" links and "spotify:track" URIs. Separate IDs with new lines.</div>
                    <QInput
                        v-model="trackIDs"
                        label="Track IDs"
                        outlined
                        dense
                        required
                        type="textarea"
                        />
                </QCardSection>
                <QCardActions align="right">
                    <QBtn type="submit" label="export" color="primary"/>
                </QCardActions>
            </QForm>
            </QTabPanel>
        </QTabPanels>
          
    </div>
</template>
<script setup lang="ts">

    import GetTracksDTO from '@/classes/getTracksDTO';
import type TrackListViewModel from '@/classes/TrackListViewModel';
    import axios, { AxiosError } from 'axios';
    import { date, Loading, Notify } from 'quasar';
    import { onBeforeMount, ref } from 'vue';

    const lists = ref<TrackListViewModel[]>([]);
    const statusCode = ref<number | null>(null);
    const processingExport = ref(false);
    const selectedLists = ref<TrackListViewModel[]>([]);

    const trackIDs = ref<string>("");

    const selectedTab = ref("list");

    onBeforeMount(async () => {
        await getLists();
    })
    
    const columns = [
        {
            name: "name",
            label: "Name",
            field: "name",
            align: "left",
            sortable: false,
        },
    ];

    async function getLists() {
        try{
            const response = await axios.get(`/api/tracklist/getalllists`);
            lists.value = response.data;
            statusCode.value = response.status;
        }
        catch(ex){
            const error = ex as AxiosError;
            statusCode.value = error.status;
        }
    }

    async function exportLists() {

        processingExport.value = true;
        Loading.show();

        try {            
            const ids = selectedLists.value.map(l => l.id);

            const response = await axios.post<Blob>(`/api/export/exportuserlist`, ids,
                {
                    responseType: 'blob'
                }
            )

            const url = window.URL.createObjectURL(response.data);
            const link = document.createElement("a");

            link.href = url;
            link.download = `spotify-track-lists ${date.formatDate(new Date(), "YYYY-MM-DD HH-mm-ss-SSS")}`
            document.body.appendChild(link);

            try {
                link.click();
            }

            finally {
                link.remove();
                setTimeout(() => {
                    window.URL.revokeObjectURL(url)
                }, 1000);
            }
        }

        catch(ex) {
            Notify.create({
                message: "Could not export data. Please try again."
            });
            console.log(ex);
        }
        finally {
            Loading.hide();
        }
    }

    async function getTracksByID() {
        const ids = trackIDs.value.split("\n").map(id => id.trim());
        console.log(ids);

        const getTracksDTO = new GetTracksDTO();
        getTracksDTO.sheetName = "Sheet1";
        getTracksDTO.trackIDs = ids;

        Loading.show();
        try {            

            const response = await axios.post<Blob>(`/api/export/exporttracksbyid`, ids,
                {
                    responseType: 'blob'
                }
            )

            const url = window.URL.createObjectURL(response.data);
            const link = document.createElement("a");

            link.href = url;
            link.download = `track-export ${date.formatDate(new Date(), "YYYY-MM-DD HH-mm-ss-SSS")}`
            document.body.appendChild(link);

            try {
                link.click();
            }

            finally {
                link.remove();
                setTimeout(() => {
                    window.URL.revokeObjectURL(url)
                }, 1000);
            }
        }

        catch(ex) {
            Notify.create({
                message: "Could not export data. Please try again."
            });
            console.log(ex);
        }
        finally {
            Loading.hide();
        }
    }
</script>