// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class VideoGenerationRequest : TeaModel {
        /// <summary>
        /// <para>The product input.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public VideoGenerationRequestInput Input { get; set; }
        public class VideoGenerationRequestInput : TeaModel {
            /// <summary>
            /// <para>The asset binding list.</para>
            /// </summary>
            [NameInMap("AssetBindings")]
            [Validation(Required=false)]
            public List<VideoGenerationRequestInputAssetBindings> AssetBindings { get; set; }
            public class VideoGenerationRequestInputAssetBindings : TeaModel {
                /// <summary>
                /// <para>The asset index, such as 0, 1, 2, or 3. The index must be consistent with the number of the image URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("AssetIndex")]
                [Validation(Required=false)]
                public int? AssetIndex { get; set; }

                /// <summary>
                /// <para>The description of the image. Examples:   </para>
                /// <ol>
                /// <item><description>Description for look_reference: front full-body outfit reference image of the person.   </description></item>
                /// <item><description>Description for scene_reference: specified apparel display scene.   </description></item>
                /// <item><description>Description for garment_reference:<br>● Front of the top.<br>● Back of the bottom.<br>● Side of the shoes.</description></item>
                /// </ol>
                /// 
                /// <b>Example:</b>
                /// <para>Front full-body outfit reference image of the person</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The asset usage. Select one of the following three values: look_reference, scene_reference, or garment_reference.<br>Description:<br>look_reference: corresponds to the full outfit effect image of the person wearing the clothes (overall visual).<br>scene_reference: corresponds to the scene reference image (usually the cover main image).<br>garment_reference: corresponds to all product detail images (including partial close-ups such as the front, back, and side of clothes, shoes, and skirts).</para>
                /// 
                /// <b>Example:</b>
                /// <para>look_reference</para>
                /// </summary>
                [NameInMap("Slot")]
                [Validation(Required=false)]
                public string Slot { get; set; }

            }

            /// <summary>
            /// <para>The extended information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Extra")]
            [Validation(Required=false)]
            public Dictionary<string, object> Extra { get; set; }

            /// <summary>
            /// <para>The list of product image URLs (1 to 8 images). The URLs must be accessible over the Internet.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Images")]
            [Validation(Required=false)]
            public List<string> Images { get; set; }

            /// <summary>
            /// <para>The 360-degree video camera movement mode. This parameter is optional and valid only when Intent.Goal is set to camera_motion. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>model-spin: model self-rotation.</description></item>
            /// <item><description>camera-orbit: 360° camera orbit.
            /// If this parameter is not specified, two videos are generated simultaneously: one for model self-rotation and one for camera orbit, with each video lasting 5 seconds.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>model-spin</para>
            /// </summary>
            [NameInMap("OrbitProfile")]
            [Validation(Required=false)]
            public string OrbitProfile { get; set; }

            /// <summary>
            /// <para>The product title. A maximum of the first 60 characters are captured.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026 New Slimming Women&quot;s Summer Dress with Mid-Length Design, High-Quality Waist Definition for a Slender Look</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The intent parameters. This parameter is currently unavailable.</para>
        /// </summary>
        [NameInMap("Intent")]
        [Validation(Required=false)]
        public VideoGenerationRequestIntent Intent { get; set; }
        public class VideoGenerationRequestIntent : TeaModel {
            /// <summary>
            /// <para>The delivery channel.</para>
            /// 
            /// <b>Example:</b>
            /// <list type="bullet">
            /// <item><description></description></item>
            /// </list>
            /// </summary>
            [NameInMap("Channel")]
            [Validation(Required=false)]
            public string Channel { get; set; }

            /// <summary>
            /// <para>The business goal. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>camera_motion: 360-degree display mode. Supports model self-rotation and camera orbit. You can use Input.OrbitProfile to select the generation method.</description></item>
            /// <item><description>scripted_video: scripted mode. You provide a script or prompt, and the system generates the video according to the script.</description></item>
            /// <item><description>auto_video: scriptless mode. You do not provide a script, and the system automatically plans the script and generates the video.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>auto_video</para>
            /// </summary>
            [NameInMap("Goal")]
            [Validation(Required=false)]
            public string Goal { get; set; }

            /// <summary>
            /// <para>The script or prompt.</para>
            /// 
            /// <b>Example:</b>
            /// <para>【2. Shot Breakdown】<br>[0-1s]【Eye-level close-up, static camera】Summer commute trousers folded on a clean tabletop; one corner is quickly unfolded to reveal the solid-color fabric and crisp crease line. The frame focuses on the trouser leg&quot;s surface smoothness and sharp appearance. [BGM/SFX: Upbeat, crisp commute-vibe background music begins]</para>
            /// <para>[1-2s]【Low-angle mid-shot, static camera】The full pair of trousers hangs freely in the air with a slight swing, showcasing the natural drape of the lightweight fabric and the complete straight-leg silhouette, then returns to a still, hanging state.</para>
            /// <para>[2-3s]【Eye-level mid-shot, static camera】A commute-styled model stands in a fitting area, holding the folded trousers at waist level with both hands, performing one up-and-down sizing gesture before holding them steady, displaying the overall proportions of the trousers in their folded state and the expected fit. [[Voiceover]: Who says wearing trousers in summer has to be stuffy? Most likely you just haven&quot;t picked the right pair.]</para>
            /// <para>[3-5s]【Eye-level full shot, slight pullback】The commute-styled model, now wearing the trousers paired with a clean commute top, takes two steps forward in a modern office building corridor, dynamically showcasing the front straight-leg silhouette, trouser leg lines, and commute outfit coordination.</para>
            /// <para>[5-7s]【Low-angle mid-shot, static camera】The commute-styled model shifts to an angled side stance, one hand in the front pocket and the other in the back pocket, displaying the cut from waist and hip down to the knee, the solid-color surface, and the clean lateral lines.</para>
            /// <para>[7-9s]【Eye-level mid-shot, static camera】The commute-styled model lifts one foot onto a low step, one hand brushes down the lower-leg trouser fabric and lightly lifts the hem, briefly exposing the ankle, showcasing the hem edge, side-seam details, and the wearing state during movement. [[Voiceover]: These ice-skin trousers are lightweight and breathable, solid-color straight-leg — looking sharp and at ease even when walking around at work.]</para>
            /// <para>[9-11s]【Overhead close-up, static camera】The lens focuses closely on the waistband area; the commute-styled model presses both hands along the waistband contour and smooths it, then pauses to display the seams and actual wearing state, clearly presenting the waistband shape and structural details.</para>
            /// <para>[11-13s]【Eye-level close-up, static camera】The commute-styled model gently lifts the fabric on both sides of the thigh with both hands, then raises one knee with a slight lateral turn before returning to a natural stance, demonstrating the actual range of motion during knee-lift and side-turn, as well as how the straight-leg trouser recovers after the foot lands.</para>
            /// <para>[13-15s]【Eye-level close-up, static camera】The commute-styled model enters the frame from the rear side, places one hand in the back pocket, then lightly traces along the back pocket edge and rear waist seam, showcasing the back pocket contour, pocket opening edge, and rear waist seam details up close. [[Voiceover]: If you&quot;re always on the move, there&quot;s room for knee lifts and side turns — commuting just got easier.]</para>
            /// <para>[15-17s]【Eye-level mid-shot, static camera】The commute-styled model faces away to display the rear silhouette of the trousers, hands naturally in pockets with a slight weight shift, then turns slightly to an angled side view so both the rear and lateral trouser lines are visible, fully presenting the rear cut and the overall line from hip and thigh down to the hem.</para>
            /// <para>[17-19s]【Eye-level full shot, smooth follow】The commute-styled model first walks sideways to the right, then transitions into a forward stride to complete the full presentation, finishing in the modern office building corridor in full commute attire, clearly showing the front straight-leg silhouette, clean lines, and overall fit. [[Voiceover]: If you like this fit, go check out the details.]</para>
            /// <para>【3. Negative/Constraint Instructions】<br>The entire video centers on the summer commute trousers; no unrelated products or multi-person interactions are allowed.</para>
            /// </summary>
            [NameInMap("Script")]
            [Validation(Required=false)]
            public string Script { get; set; }

        }

        /// <summary>
        /// <para>The output parameters.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public VideoGenerationRequestOutput Output { get; set; }
        public class VideoGenerationRequestOutput : TeaModel {
            /// <summary>
            /// <para>The video duration in seconds, which varies based on Intent.Goal. auto_video supports 5 to 15 seconds, and scripted_video supports 5 to 30 seconds. In camera_motion mode, effects for other durations cannot be guaranteed. Therefore, the video duration is not adjusted based on user input. The default duration of 5 seconds per stream is used, and no error is reported for this. If a single stream is selected through Input.OrbitProfile, one 5-second video is generated. If this parameter is not specified, two 5-second videos are generated, totaling 10 seconds, and they are not spliced into a single video.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public long? Duration { get; set; }

            /// <summary>
            /// <para>The output resolution.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1080p</para>
            /// </summary>
            [NameInMap("Quality")]
            [Validation(Required=false)]
            public string Quality { get; set; }

            /// <summary>
            /// <para>The aspect ratio, which varies based on Intent.Goal. auto_video and scripted_video support only 9:16. camera_motion does not use this field to specify the aspect ratio. The output ratio follows the main image of the person, and no error is reported if the requested ratio differs from the recommended ratio. Upload a 3:4 main image of the person. Other ratios such as 9:16 cannot guarantee the effect and are not recommended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9:16</para>
            /// </summary>
            [NameInMap("Ratio")]
            [Validation(Required=false)]
            public string Ratio { get; set; }

        }

    }

}
