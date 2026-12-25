// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobAgentServiceConfig : TeaModel {
        /// <summary>
        /// <para>是否为作业开通伴生 AgentService，缺省 false</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>Name/Value 环境变量列表，不能覆盖平台保留变量。GetRLJob 对 E2B_API_KEY 和平台指定凭据项的 Value 返回 *，其他值保持不变；不保证所有自定义敏感值均会自动脱敏。</para>
        /// </summary>
        [NameInMap("Env")]
        [Validation(Required=false)]
        public List<RLJobAgentServiceEnvVar> Env { get; set; }

    }

}
