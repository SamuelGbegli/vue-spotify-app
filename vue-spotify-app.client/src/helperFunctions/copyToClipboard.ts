import { copyToClipboard, Notify } from "quasar";

// Function to copy text to the clipboard.
export default function copyItem(itemToCopy: string, itemDescriptor: string = "item"){
    copyToClipboard(itemToCopy).then(() => {
        // Show notification if text has been copied.  
        Notify.create({
            message: `Successfully copied ${itemDescriptor} to clipboard.`,
            color: "green"
          });
        })
        // Show notification if text fails to be copied.  
        .catch((err) => {
          Notify.create({
            message: `Failed to copy ${itemDescriptor}.`,
            color: "red"
          });
        });
}