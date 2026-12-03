// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ConnectorProperties : TeaModel {
        /// <summary>
        /// <para>The channel type. Valid values: custom, apig. This parameter is optional for model_service. Default value: custom.</para>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("channelType")]
        [Validation(Required=false)]
        public string ChannelType { get; set; }

        /// <summary>
        /// <para>The sample request body provided by the user to verify endpoint connectivity. This parameter is required when dryRun is set to All and type is set to agent_app, and is not persisted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;input&quot;:&quot;Hello&quot;}</para>
        /// </summary>
        [NameInMap("dryRunRequestBody")]
        [Validation(Required=false)]
        public string DryRunRequestBody { get; set; }

        /// <summary>
        /// <para>The number of retry attempts to invoke the dial test registration service after a service invocation has failed. Valid values: 0 to 10. Default value: 3.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("maxRetries")]
        [Validation(Required=false)]
        public string MaxRetries { get; set; }

        /// <summary>
        /// <para>The supported model list in comma-separated format. This parameter is required for model_service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-max</para>
        /// </summary>
        [NameInMap("modelList")]
        [Validation(Required=false)]
        public string ModelList { get; set; }

        /// <summary>
        /// <para>The network type. Valid values: internet, aliyun-vpc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>internet</para>
        /// </summary>
        [NameInMap("network")]
        [Validation(Required=false)]
        public string Network { get; set; }

        /// <summary>
        /// <para>The protocol type. Valid values: openai, openai-compatible, anthropic. This parameter is required for model_service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>openai-compatible</para>
        /// </summary>
        [NameInMap("protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The QPS limit for the dial test registration service. A value of 0 indicates no throttling. Otherwise, valid values are 0.1 to 1000. Default value: 20 for agent_app and 100 for model_service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("qpsLimit")]
        [Validation(Required=false)]
        public string QpsLimit { get; set; }

        /// <summary>
        /// <para>The region. This parameter is required when the network type is aliyun-vpc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The JSON Path extraction path for the response body. This parameter is optional for agent_app.</para>
        /// 
        /// <b>Example:</b>
        /// <para>$.choices[0].message.content</para>
        /// </summary>
        [NameInMap("responseBodyPath")]
        [Validation(Required=false)]
        public string ResponseBodyPath { get; set; }

        /// <summary>
        /// <para>The security group ID. This parameter is optional for agent_app.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1fg655nh68xyz9****</para>
        /// </summary>
        [NameInMap("securityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

        /// <summary>
        /// <para>The timeout for a single call in milliseconds. Valid values: 1000 to 1800000. Default value: 300000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30000</para>
        /// </summary>
        [NameInMap("timeoutMs")]
        [Validation(Required=false)]
        public string TimeoutMs { get; set; }

        /// <summary>
        /// <para>The vSwitch ID. This parameter is optional for agent_app.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1s5fnvk4gn2tws0****</para>
        /// </summary>
        [NameInMap("vSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The VPC ID. This parameter is optional for agent_app.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1qpo0x2n5g0a4tz****</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
