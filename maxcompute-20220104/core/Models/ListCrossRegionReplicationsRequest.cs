// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListCrossRegionReplicationsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the backup region. If this parameter is omitted or left empty, the query scope includes all backup regions that meet the other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("backupRegion")]
        [Validation(Required=false)]
        public string BackupRegion { get; set; }

        /// <summary>
        /// <para>A legacy compatibility parameter. You can omit this parameter. Passing a value for this parameter does not change the query start point. Use pageNumber to specify the page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("marker")]
        [Validation(Required=false)]
        public long? Marker { get; set; }

        /// <summary>
        /// <para>A legacy compatibility parameter. You can omit this parameter. Passing a value for this parameter does not change the number of entries per page. Use pageSize to specify the number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxItem")]
        [Validation(Required=false)]
        public long? MaxItem { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of tasks to return per page. Default value: 10. The value must be greater than 0. If the value exceeds 50, it is processed as 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The name of the source MaxCompute project. The name is matched exactly. If this parameter is omitted or left empty, the query scope includes all projects that meet the other conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The tenant ID, which is used to filter the replication tasks of the tenant. If this parameter is omitted or left empty, the tenant ID corresponding to the current request identity is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000000000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
