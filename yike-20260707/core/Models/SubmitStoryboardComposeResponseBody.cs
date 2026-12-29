// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardComposeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Status&quot;:&quot;generating&quot;,&quot;Type&quot;:&quot;video&quot;,&quot;Name&quot;:&quot;47_0b24835a7a474cb1ae59a654eb583b62&quot;}]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<SubmitStoryboardComposeResponseBodyArtifacts> Artifacts { get; set; }
        public class SubmitStoryboardComposeResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The ID of the asset, which is the media asset ID obtained after registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx77i16crgqtn96ip914bmixxxx</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The name of the asset. The name of the same asset must remain consistent across calls.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_pre</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The status of the asset. Valid values: generating, completed, and failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>generating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The Asset Type. Valid values: image, audio, video, document, mainBody, and editing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>editing</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The job ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d89255015be749b0a449f6f72c07eef0</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1A98A-6958-53F5-A59C-4DBA1A688952</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
