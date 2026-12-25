// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class SubmitOperationTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the check item.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListCheckResult~~">ListCheckResult</a> operation to retrieve the check item ID.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>132</para>
        /// </summary>
        [NameInMap("CheckId")]
        [Validation(Required=false)]
        public long? CheckId { get; set; }

        /// <summary>
        /// <para>The dimension of the operation task to submit. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>INSTANCE: Instance dimension.</description></item>
        /// <item><description>CHECK_ID: Check item dimension.</description></item>
        /// </list>
        /// <para>This parameter is required. If this parameter is not specified, the service returns CspmParamIllegal (HTTP 400).</para>
        /// 
        /// <b>Example:</b>
        /// <para>CHECK_ID</para>
        /// </summary>
        [NameInMap("DimensionType")]
        [Validation(Required=false)]
        public string DimensionType { get; set; }

        /// <summary>
        /// <para>The asset information required to submit the instance task.</para>
        /// </summary>
        [NameInMap("OperationTaskInstances")]
        [Validation(Required=false)]
        public List<SubmitOperationTaskRequestOperationTaskInstances> OperationTaskInstances { get; set; }
        public class SubmitOperationTaskRequestOperationTaskInstances : TeaModel {
            /// <summary>
            /// <para>The instance ID of the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-uf6533m4vuo3oa33****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The ID of the region where the server resides.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the task to roll back.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7d0b10e35e80c9e5ebac5f1054****</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The asset vendor. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Alibaba Cloud asset</description></item>
            /// <item><description><b>1</b>: Non-cloud asset</description></item>
            /// <item><description><b>2</b>: IDC asset</description></item>
            /// <item><description><b>3</b>, <b>4</b>, <b>5</b>, <b>7</b>: Assets on other clouds</description></item>
            /// <item><description><b>8</b>: Lightweight asset</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("Vendor")]
            [Validation(Required=false)]
            public string Vendor { get; set; }

        }

        /// <summary>
        /// <para>The association key for cross-page selection when submitting the operation.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~CreateAssetSelectionConfig~~">CreateAssetSelectionConfig</a> operation and use the BusinessType field to obtain the association key.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>CSPM_OPERATION_RELATION_KEY_173***</para>
        /// </summary>
        [NameInMap("RelationKey")]
        [Validation(Required=false)]
        public string RelationKey { get; set; }

        /// <summary>
        /// <para>The temporary parameters required for the repair task.</para>
        /// </summary>
        [NameInMap("RepairTempParam")]
        [Validation(Required=false)]
        public List<SubmitOperationTaskRequestRepairTempParam> RepairTempParam { get; set; }
        public class SubmitOperationTaskRequestRepairTempParam : TeaModel {
            /// <summary>
            /// <para>The name of the temporary repair parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IPPort</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The value of the temporary repair parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1XX.1XX</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to retrieve this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The type of the task to submit. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>REPAIR: Repair task.</description></item>
        /// <item><description>ROLLBACK: Rollback task.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>REPAIR</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
