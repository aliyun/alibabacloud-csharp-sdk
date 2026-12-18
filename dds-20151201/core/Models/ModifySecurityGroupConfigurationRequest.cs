// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dds20151201.Models
{
    public class ModifySecurityGroupConfigurationRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the instance. You can modify the security group configuration only when the instance is in the <c>Running</c> state. Before invoking this operation, you can invoke <b>DescribeDBInstanceAttribute</b> to query the instance status <b>DBInstanceStatus</b>.</para>
        /// <para>If the query result is <c>Running</c> but the modification still returns <c>OperationDenied.DBInstanceStatus</c>, check whether the instance is being migrated, restarted, or undergoing a configuration change. Wait for Related operations to complete, query the instance status again, and then retry.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dds-bpxxxxxxxx</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the ECS security group.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can associate up to 10 ECS security groups with a single instance.</description></item>
        /// <item><description>You can call the ECS <a href="https://help.aliyun.com/document_detail/25556.html">DescribeSecurityGroup</a> operation to query the security group IDs in the target region.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bpxxxxxxxx</para>
        /// </summary>
        [NameInMap("SecurityGroupId")]
        [Validation(Required=false)]
        public string SecurityGroupId { get; set; }

    }

}
