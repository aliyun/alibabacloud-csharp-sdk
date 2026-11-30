// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class BriefDeploymentTarget : TeaModel {
        /// <summary>
        /// <para>The deployment mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PER_JOB</para>
        /// </summary>
        [NameInMap("mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The name.</para>
        /// <list type="bullet">
        /// <item><description>perjob type: Use the deployment target name, which can be obtained by calling the ListDeploymentTargets operation.</description></item>
        /// <item><description>session type: Use the session cluster name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>default-queue</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
