<template>
    <QItem>
        <QItemSection avatar>
            <QImg width="70px" :src="getImage()"/>
        </QItemSection>
        <!--Section for tracks-->
        <QItemSection v-if="props.type === 'track'">
            <div class="text-h6">{{ (item as TrackViewModel).name }} ({{ ConvertMilisecondsToMinutesAndSeconds((item as TrackViewModel).length) }})</div>
            <div class="text-subtitle2">
                {{(item as TrackViewModel).artists.map(a => a.name).join(", ")}}
            </div>
            <div class="text-subtitle2">{{ (item as TrackViewModel).albumName }}</div>
        </QItemSection>
        <!--Section for albums-->
        <QItemSection v-if="props.type === 'album'">
            <div class="text-h6">{{ (item as AlbumViewModel).name }}</div>
            <div class="text-subtitle2">
                {{ `${(item as AlbumViewModel).albumType} by ${(item as AlbumViewModel).artists.map(a => a.name).join(", ")}`  }}
            </div>            
            <div class="text-subtitle2">{{ (item as AlbumViewModel).numberOfTracks }} track(s) - {{ (item as AlbumViewModel).releaseDate }}</div>
        </QItemSection>
        <!--Section for artists-->
        <QItemSection v-if="props.type === 'artist'">
            <div class="text-h6">{{ (item as ArtistViewModel).name }}</div>
        </QItemSection>
        <!--Section for playlists-->
        <QItemSection v-if="props.type === 'playlist'">
            <div class="text-h6">{{ (item as PlaylistViewModel).name }}</div>
            <div class="text-subtitle2">{{ (item as PlaylistViewModel).ownerName }}</div>
        </QItemSection>
        <!--Section for shows-->
        <QItemSection v-if="props.type === 'show'">
            <div class="text-h6">{{ (item as ShowViewModel).name }}</div>
            <div class="text-subtitle2">{{ `${(item as ShowViewModel).totalEpisodes} ${(item as ShowViewModel).totalEpisodes === 1 ? 'episode' : 'episodes'}` }}</div>
        </QItemSection>
        <!--Section for episodes-->
        <QItemSection v-if="props.type === 'episode'">
            <div class="text-h6">{{ (item as EpisodeViewModel).name }}</div>
            <div class="text-subtitle2">{{ (item as EpisodeViewModel).releaseDate }}</div>
            <div class="text-subtitle2">{{ ConvertMilisecondsToMinutesAndSeconds((item as EpisodeViewModel).duration) }}</div>
        </QItemSection>
        <!--Section for audiobooks-->
        <QItemSection v-if="props.type === 'audiobook'">
            <div class="text-h6">{{ (item as AudiobookViewModel).name }}</div>
            <div class="text-subtitle2">{{ `By ${(item as AudiobookViewModel).authors.join(", ")}` }}</div>
            <div class="text-subtitle2">{{ `Narrated by: ${(item as AudiobookViewModel).narrators.join(", ")}` }}</div>
        </QItemSection>
        <QItemSection side>
            <QBtnDropdown
                split
                label="View"
                :to="getViewLink()"
                >
                <QList role="menu" style="min-width: 150px">
                        <QItem clickable v-close-popup @click="copyItem(item.id)">
                            <QItemSection>
                            <QItemLabel>Copy ID</QItemLabel>
                            </QItemSection>
                        </QItem>
                        <QItem v-if="props.type === 'track'" clickable v-close-popup @click="openQueueDialog([(item as TrackViewModel)])">
                            <QItemSection>
                            <QItemLabel>Add to queue</QItemLabel>
                            </QItemSection>
                        </QItem>
                        <QItem clickable v-close-popup>
                            <QItemSection>
                            <QItemLabel>Play (coming soon)</QItemLabel>
                            </QItemSection>
                        </QItem>
                    </QList>
            </QBtnDropdown>
        </QItemSection>
    </QItem>
</template>

<script setup lang="ts">
    import type AlbumViewModel from '@/classes/albumViewModel';
    import type ArtistViewModel from '@/classes/artistViewModel';
    import type AudiobookViewModel from '@/classes/audiobookViewModel';
    import type EpisodeViewModel from '@/classes/episodeViewModel';
    import type PlaylistViewModel from '@/classes/playlistViewModel';
    import type ShowViewModel from '@/classes/showViewModel';
    import TrackViewModel from '@/classes/trackViewModel';
    import ConvertMilisecondsToMinutesAndSeconds from '@/helperFunctions/convertMilisecondsToMinutesAndSeconds';
    import copyItem from '@/helperFunctions/copyToClipboard';
    import openQueueDialog from '@/helperFunctions/openQueueDialog';
    import { onMounted } from 'vue';

    const props = defineProps<{
        item: TrackViewModel | AlbumViewModel | ArtistViewModel | PlaylistViewModel | ShowViewModel | EpisodeViewModel | AudiobookViewModel,
        type: string
    }>();

    onMounted(() => {
        getImage();
    });

    function getImage(){
        switch (props.type) {
            case "track":
                return (props.item as TrackViewModel).albumCover;
            case "album":
                return (props.item as AlbumViewModel).imageURL;
            case "artist":
                return (props.item as ArtistViewModel).imageLink;
            case "playlist":
                return (props.item as PlaylistViewModel).imageLink;
            case "show":
                return (props.item as ShowViewModel).imageLink;
            case "episode":
                return (props.item as EpisodeViewModel).imageLink;
            case "audiobook":
                return (props.item as AudiobookViewModel).imageLink;
            default:
                return "";
        }
    }

    function getViewLink(){
        switch (props.type) {
            case "track":
                return `/viewtrack/${props.item.id}`;
            case "album":
                return `/album/${props.item.id}`;
            default:
                return "";
        }
    }
</script>