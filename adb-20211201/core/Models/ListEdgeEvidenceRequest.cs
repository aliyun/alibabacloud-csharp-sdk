// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ListEdgeEvidenceRequest : TeaModel {
        /// <summary>
        /// <para>The pagination cursor. Do not specify this parameter for the first query. For subsequent queries, specify the NextProcessId returned from the previous page. The result does not include the evidence corresponding to the cursor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>202608061300000000</para>
        /// </summary>
        [NameInMap("AfterProcessId")]
        [Validation(Required=false)]
        public string AfterProcessId { get; set; }

        /// <summary>
        /// <para>The ID of the AnalyticDB for MySQL Data Lakehouse Edition cluster for which you want to query lineage information.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-bp1d8lbdj22rx****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The maximum number of evidence records to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the region where the target cluster resides. You can call DescribeRegions to query supported regions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The canonical physical identifier of the source object. Use the SourceObjectName and TargetObjectName of the same relationship returned by GetLineageEdges.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE.adb.123456</para>
        /// </summary>
        [NameInMap("SourceObjectName")]
        [Validation(Required=false)]
        public string SourceObjectName { get; set; }

        /// <summary>
        /// <para>The canonical physical identifier of the target object. The source object points to the target object. Keep the direction consistent when you query the lineage.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE.adb.654321</para>
        /// </summary>
        [NameInMap("TargetObjectName")]
        [Validation(Required=false)]
        public string TargetObjectName { get; set; }

    }

}
