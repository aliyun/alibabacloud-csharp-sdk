// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateDisasterRecoveryRequest : TeaModel {
        /// <summary>
        /// <para>The name of the MaxCompute project for which zone-disaster recovery is to be enabled. This parameter is required.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The ID of the region where the project resides. The server preferentially uses the region of the default quota of the project. If the project does not return this region, you must specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ID of the tenant to which the project belongs. If this parameter is omitted or an empty string is passed, the tenant ID corresponding to the current request identity is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000000000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
