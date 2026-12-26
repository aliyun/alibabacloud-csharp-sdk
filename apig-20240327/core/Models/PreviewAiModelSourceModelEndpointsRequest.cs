// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class PreviewAiModelSourceModelEndpointsRequest : TeaModel {
        /// <summary>
        /// <para>The service address in the draft, excluding credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://ark.cn-beijing.volces.com/api/v3">https://ark.cn-beijing.volces.com/api/v3</a></para>
        /// </summary>
        [NameInMap("address")]
        [Validation(Required=false)]
        public string Address { get; set; }

        /// <summary>
        /// <para>The ID of the gateway used by the wizard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-d00000000000000000000</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The model card IDs for proactive synchronization. Specify either this parameter or model names.</para>
        /// </summary>
        [NameInMap("modelCardIds")]
        [Validation(Required=false)]
        public List<string> ModelCardIds { get; set; }

        /// <summary>
        /// <para>The model names used when creating or appending models. Specify either this parameter or model card IDs.</para>
        /// </summary>
        [NameInMap("modelNames")]
        [Validation(Required=false)]
        public List<string> ModelNames { get; set; }

        /// <summary>
        /// <para>The ID of the bound model source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ms-d00000000000000000000</para>
        /// </summary>
        [NameInMap("modelSourceId")]
        [Validation(Required=false)]
        public string ModelSourceId { get; set; }

        /// <summary>
        /// <para>The provider in the draft.</para>
        /// 
        /// <b>Example:</b>
        /// <para>doubao</para>
        /// </summary>
        [NameInMap("provider")]
        [Validation(Required=false)]
        public string Provider { get; set; }

        /// <summary>
        /// <para>The ID of the existing service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>svc-d00000000000000000000</para>
        /// </summary>
        [NameInMap("serviceId")]
        [Validation(Required=false)]
        public string ServiceId { get; set; }

    }

}
