// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Gpdb20160503.Models
{
    public class GetAccountResponseBody : TeaModel {
        /// <summary>
        /// <para>The modified description of the account. The description must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must start with a Chinese or English letter.</description></item>
        /// <item><description>It cannot start with <c>http://</c> or <c>https://</c>.</description></item>
        /// <item><description>It can contain Chinese characters, English letters, underscores (_), hyphens (-), and digits.</description></item>
        /// <item><description>It must be 2 to 256 characters in length.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>The instance used for logon is DBInstanceId. The logon name is AccountName</para>
        /// </summary>
        [NameInMap("AccountDescription")]
        [Validation(Required=false)]
        public string AccountDescription { get; set; }

        /// <summary>
        /// <para>The initial account name. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It can contain lowercase letters, digits, and underscores (_).</description></item>
        /// <item><description>It must start with a lowercase letter and end with a lowercase letter or a digit.</description></item>
        /// <item><description>It cannot start with gp.</description></item>
        /// <item><description>It must be 2 to 16 characters in length.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testaccount</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The status of the database account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Creating.</description></item>
        /// <item><description><b>1</b>: Active.</description></item>
        /// <item><description><b>3</b>: Deleting.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AccountStatus")]
        [Validation(Required=false)]
        public string AccountStatus { get; set; }

        /// <summary>
        /// <para>The type of the host account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Normal</b>: standard account.</description></item>
        /// <item><description><b>Admin</b>: administrator account.</description></item>
        /// </list>
        /// <para>For more information about the permissions of host accounts, see <a href="https://help.aliyun.com/document_detail/176240.html">Host permissions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("AccountType")]
        [Validation(Required=false)]
        public string AccountType { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/86911.html">DescribeDBInstances</a> operation to query the details of all AnalyticDB for PostgreSQL instances in a specific region, including the instance IDs.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>gp-xxxxxxxxx</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>CA7E4276-E2D5-5F8D-AF06-9EAB3F6C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
