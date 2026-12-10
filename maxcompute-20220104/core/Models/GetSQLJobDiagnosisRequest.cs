// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetSQLJobDiagnosisRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the SQL job instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20250101000000000g0000000001</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The real-time diagnostic task ID. If omitted, both projectName and instanceId must be provided.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5f6db3ed-0331-30a1-b657-b64621d1eb15</para>
        /// </summary>
        [NameInMap("jobInsightId")]
        [Validation(Required=false)]
        public string JobInsightId { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute project to which the job instance belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The region ID. If omitted, the region where the current request is made is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The tenant ID. If omitted, the tenant to which the current request belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
