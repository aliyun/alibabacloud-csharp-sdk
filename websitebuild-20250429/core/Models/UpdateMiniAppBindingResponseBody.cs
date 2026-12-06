// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class UpdateMiniAppBindingResponseBody : TeaModel {
        /// <summary>
        /// <para>The request result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public UpdateMiniAppBindingResponseBodyData Data { get; set; }
        public class UpdateMiniAppBindingResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the privacy statement draft associated with the current candidate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>draft-123e4567-e89b-42d3-a456-426614174000</para>
            /// </summary>
            [NameInMap("PrivacyDraftId")]
            [Validation(Required=false)]
            public string PrivacyDraftId { get; set; }

            /// <summary>
            /// <para>The version check value of the current privacy statement, which is used to check whether the corresponding privacy statement has changed upon confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sha256:bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb</para>
            /// </summary>
            [NameInMap("PrivacyRevision")]
            [Validation(Required=false)]
            public string PrivacyRevision { get; set; }

            /// <summary>
            /// <para>The readback status of the WeChat privacy statement. A value of READY indicates that the readback is ready.</para>
            /// 
            /// <b>Example:</b>
            /// <para>READY</para>
            /// </summary>
            [NameInMap("ReadbackStatus")]
            [Validation(Required=false)]
            public string ReadbackStatus { get; set; }

            /// <summary>
            /// <para>The incrementing revision number of the privacy statement draft.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>The processing status of the privacy statement draft. A value of CONFIRMED indicates that the draft is confirmed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONFIRMED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Indicates whether the request is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
