// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardShotGenerateResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of output assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Status&quot;:&quot;generating&quot;, &quot;Type&quot;: &quot;video&quot;, &quot;Name&quot;: &quot;shot_02&quot;}]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<SubmitStoryboardShotGenerateResponseBodyArtifacts> Artifacts { get; set; }
        public class SubmitStoryboardShotGenerateResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The asset ID, which is the media asset ID obtained after registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx77i16crgqtn96ip914bmixxxx</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The asset name. The name of the same asset must remain consistent across consecutive calls.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_00x</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The asset status. Valid values: generating, completed, and failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>completed</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The asset type. Valid values: image, audio, video, document, mainBody, and editing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>batch_cf547e0d29a94b5f</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1A984-B0BB-5E82-BEF5-C3D137B80A9C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
