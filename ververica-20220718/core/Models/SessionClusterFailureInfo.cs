// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SessionClusterFailureInfo : TeaModel {
        /// <summary>
        /// <para>The failure time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1660120062</para>
        /// </summary>
        [NameInMap("failedAt")]
        [Validation(Required=false)]
        public long? FailedAt { get; set; }

        /// <summary>
        /// <para>The failure message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Session集群启动失败。</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The failure cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>KubernetesDeploymentNotProgressing</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

    }

}
