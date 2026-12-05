import type TrackViewModel from "@/classes/trackViewModel";
import AddTrackToQueueDialog from "@/dialogs/addTrackToQueueDialog.vue";
import { Dialog } from "quasar";

export default function openQueueDialog(tracks: TrackViewModel[]) {
    Dialog.create({
      component: AddTrackToQueueDialog,
      componentProps: {
        tracks: tracks
      }
    }).onOk(async (data) => {

    });
  }