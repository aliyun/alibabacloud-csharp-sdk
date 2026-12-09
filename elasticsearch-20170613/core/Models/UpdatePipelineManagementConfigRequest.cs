// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class UpdatePipelineManagementConfigRequest : TeaModel {
        /// <summary>
        /// <para>The list of access addresses of the Elasticsearch instance where Kibana is deployed after Kibana pipeline management is enabled.</para>
        /// </summary>
        [NameInMap("endpoints")]
        [Validation(Required=false)]
        public List<string> Endpoints { get; set; }

        /// <summary>
        /// <para>The ID of the Elasticsearch instance used for pipeline management.</para>
        /// 
        /// <b>Example:</b>
        /// <para>es-cn-n6w1o1x0w001c****</para>
        /// </summary>
        [NameInMap("esInstanceId")]
        [Validation(Required=false)]
        public string EsInstanceId { get; set; }

        /// <summary>
        /// <para>The password used to log on to Kibana.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Qm7!ab****cd8Rst9</para>
        /// </summary>
        [NameInMap("password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The list of pipelines managed by Kibana.</para>
        /// </summary>
        [NameInMap("pipelineIds")]
        [Validation(Required=false)]
        public List<string> PipelineIds { get; set; }

        /// <summary>
        /// <para>The pipeline management mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ES: Kibana pipeline management</description></item>
        /// <item><description>MULTIPLE_PIPELINE: configuration file management</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ES</para>
        /// </summary>
        [NameInMap("pipelineManagementType")]
        [Validation(Required=false)]
        public string PipelineManagementType { get; set; }

        /// <summary>
        /// <para>The username used to log on to Kibana.</para>
        /// 
        /// <b>Example:</b>
        /// <para>elastic</para>
        /// </summary>
        [NameInMap("userName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
