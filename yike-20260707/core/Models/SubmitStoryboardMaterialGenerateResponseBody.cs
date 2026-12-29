// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class SubmitStoryboardMaterialGenerateResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of artifacts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        /// &quot;name&quot;:&quot;inf&quot;
        /// }]</para>
        /// </summary>
        [NameInMap("Artifacts")]
        [Validation(Required=false)]
        public List<SubmitStoryboardMaterialGenerateResponseBodyArtifacts> Artifacts { get; set; }
        public class SubmitStoryboardMaterialGenerateResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>The artifact ID, which is the media asset ID obtained after registration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxx77i16crgqtn96ip914bmixxxx</para>
            /// </summary>
            [NameInMap("AssetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>The artifact name. The name of the same artifact must remain consistent across consecutive calls.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test_00x</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The artifact status. Valid values: generating, completed, failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>generating</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The asset type. Valid values: image, audio, video, document, mainBody, editing.</para>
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
        /// <para>batch_cc3434b015734059</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1570B-1F60-5A60-8864-E45E1990B315</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
