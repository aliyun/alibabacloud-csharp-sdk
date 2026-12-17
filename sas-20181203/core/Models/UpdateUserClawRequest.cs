// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateUserClawRequest : TeaModel {
        /// <summary>
        /// <para>The new API key for the model service. This parameter is optional. If this parameter is not empty, the API key is updated, encrypted, and stored, and then pushed to running instances to take effect. If this parameter is empty or not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sk-demo****</para>
        /// </summary>
        [NameInMap("ApiKey")]
        [Validation(Required=false)]
        public string ApiKey { get; set; }

        /// <summary>
        /// <para>The unique ID of the SasClaw instance to be updated. The ID is a 32-character hexadecimal string without hyphens, formatted as a UUID. This parameter is required. If this parameter is empty, a PARAM_ERROR error is returned. If the instance does not exist or does not belong to the current account, a NOT_FOUND error is returned. If the instance is not in the RUNNING state, an INVALID_STATUS error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b7e2f9a4c1d84e6f9a0b3c5d7e8f1a2b</para>
        /// </summary>
        [NameInMap("ClawId")]
        [Validation(Required=false)]
        public string ClawId { get; set; }

        /// <summary>
        /// <para>The new description or remark for the instance. This parameter is optional. If this parameter is specified, the description is updated. The default value upon creation is a hyphen (-). If this parameter is not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The new model name. This parameter is optional. If this parameter is not empty, the model name is updated and pushed to running instances along with the API key to take effect. If this parameter is empty or not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The new source CIDR block for the security group whitelist, which is used to allow access to the instance from source IP addresses. This parameter is optional. If this parameter is specified, the CIDR block is updated and the security group whitelist rules of the instance are synchronously updated. If this parameter is not specified, the original value is retained.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XX.XX</para>
        /// </summary>
        [NameInMap("WhiteIp")]
        [Validation(Required=false)]
        public string WhiteIp { get; set; }

    }

}
