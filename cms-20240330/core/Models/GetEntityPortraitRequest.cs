// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitRequest : TeaModel {
        /// <summary>
        /// <para>The comma-separated cognitive dimension identifiers. If you do not specify this parameter, all dimensions are returned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>user_input: User input. Facts provided by the user, which serve as the foundation for other dimensions.</description></item>
        /// <item><description>infrastructure: Infrastructure and runtime foundation.</description></item>
        /// <item><description>compute: Computing power supply and elasticity.</description></item>
        /// <item><description>workload: Applications and workloads.</description></item>
        /// <item><description>delivery: CI/CD and changes.</description></item>
        /// <item><description>dependency: External dependencies.</description></item>
        /// <item><description>security: Security, identity, and compliance.</description></item>
        /// <item><description>resilience: Resilience, backup and recovery.</description></item>
        /// <item><description>observability: Observability overwrite and diagnostics capabilities.
        /// acs.ack.cluster and k8s.cluster currently use the same set of dimensions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure,workload</para>
        /// </summary>
        [NameInMap("dims")]
        [Validation(Required=false)]
        public string Dims { get; set; }

    }

}
