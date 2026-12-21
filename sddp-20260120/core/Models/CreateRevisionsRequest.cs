// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sddp20260120.Models
{
    public class CreateRevisionsRequest : TeaModel {
        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to synchronize the changes to associated read-only instances. Default value: false.</para>
        /// </summary>
        [NameInMap("IsSyncReadOnlyResult")]
        [Validation(Required=false)]
        public bool? IsSyncReadOnlyResult { get; set; }

        /// <summary>
        /// <para>The list of detection results to be corrected. Each item corresponds to a column to be corrected. If the list is empty, no correction records are created.</para>
        /// </summary>
        [NameInMap("RevisionList")]
        [Validation(Required=false)]
        public List<CreateRevisionsRequestRevisionList> RevisionList { get; set; }
        public class CreateRevisionsRequestRevisionList : TeaModel {
            /// <summary>
            /// <para>The name of the column.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_column</para>
            /// </summary>
            [NameInMap("ColumnName")]
            [Validation(Required=false)]
            public string ColumnName { get; set; }

            /// <summary>
            /// <para>The data source ID of the asset to be corrected. Specify the DataAssetSourceId from the detection results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DataAssetSourceId")]
            [Validation(Required=false)]
            public string DataAssetSourceId { get; set; }

            /// <summary>
            /// <para>The name of the database.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SampleName</para>
            /// </summary>
            [NameInMap("DataSourceName")]
            [Validation(Required=false)]
            public string DataSourceName { get; set; }

            /// <summary>
            /// <para>The ID of the data asset instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-example001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The product name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RDS</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-zhangjiakou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the risk level after correction. If not specified, the system determines the risk level based on the correction rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RevisionRiskLevelId")]
            [Validation(Required=false)]
            public long? RevisionRiskLevelId { get; set; }

            /// <summary>
            /// <para>The ID of the detection rule to be used after correction.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RevisionRuleId")]
            [Validation(Required=false)]
            public long? RevisionRuleId { get; set; }

            /// <summary>
            /// <para>The name of the table.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_table</para>
            /// </summary>
            [NameInMap("TableName")]
            [Validation(Required=false)]
            public string TableName { get; set; }

            /// <summary>
            /// <para>The ID of the task that generated the detection results to be corrected.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public long? TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the detection template used for correction. If not specified, the primary detection template of the current account is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public long? TemplateId { get; set; }

        }

    }

}
