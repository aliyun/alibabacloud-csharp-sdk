// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateUserClawRequest : TeaModel {
        /// <summary>
        /// <para>The API key for the model service. Optional. If this parameter is empty, the server default value is used. If the default value is also empty, a PARAM_ERROR error is returned. The API key is encrypted before storage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sk-demo****</para>
        /// </summary>
        [NameInMap("ApiKey")]
        [Validation(Required=false)]
        public string ApiKey { get; set; }

        /// <summary>
        /// <para>The name of the model. Optional. If this parameter is empty, the server default model is used. If the default model is also empty, a PARAM_ERROR error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        /// <summary>
        /// <para>The source CIDR block for the security group whitelist, which allows source IP addresses to access the instance. Optional. Default value: an empty string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XX.XX</para>
        /// </summary>
        [NameInMap("WhiteIp")]
        [Validation(Required=false)]
        public string WhiteIp { get; set; }

    }

}
