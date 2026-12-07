// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetYaoChiAgentRequest : TeaModel {
        /// <summary>
        /// <para>The additional information, which is a JSON string. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("ExtraInfo")]
        [Validation(Required=false)]
        public string ExtraInfo { get; set; }

        /// <summary>
        /// <para>The paths of multimodal resources, such as OSS paths. This parameter is optional and required for multimodal interaction. Separate multiple paths with commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;yaochi-agent/112xxxxx/2026-06-06/9273yyyyy/iwzzzzz.png&quot;]</para>
        /// </summary>
        [NameInMap("ImageKeys")]
        [Validation(Required=false)]
        public string ImageKeys { get; set; }

        /// <summary>
        /// <para>The natural language description of the query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Are there any issues or abnormalities with my instance rm-xxx?</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The session ID, which is a UUID string. This parameter is optional. If this parameter is not specified, a new session is created. To maintain context in a conversation, keep the same session ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The source cloud service. This parameter is optional. It specifies the cloud service to which the Q&amp;A belongs. If this parameter is not specified, the default value is yaochi.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yaochi</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
