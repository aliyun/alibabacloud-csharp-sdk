// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEntityPortraitRequest : TeaModel {
        /// <summary>
        /// <para>The comma-separated IDs of cognitive dimensions. If you do not specify this parameter, all dimensions are returned. Valid values: user_input (user input and user-provided facts, serving as the foundation for other dimensions), infrastructure (infrastructure and runtime foundation), compute (computing power supply and elasticity), workload (applications and workloads), delivery (CI/CD and changes), dependency (external dependencies), security (security, identity, and compliance), resilience (resilience, backup and recovery), and observability (observability overwrite and diagnostics capabilities). acs.ack.cluster and k8s.cluster currently use the same set of dimensions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>infrastructure,workload</para>
        /// </summary>
        [NameInMap("dims")]
        [Validation(Required=false)]
        public string Dims { get; set; }

    }

}
