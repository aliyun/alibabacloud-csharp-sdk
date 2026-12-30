// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CreateAccountShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The description of the account. The description must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It cannot start with <c>http://</c> or <c>https://</c>.</description></item>
        /// <item><description>It can be up to 256 characters in length.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Database connection test account</para>
        /// </summary>
        [NameInMap("AccountDescription")]
        [Validation(Required=false)]
        public string AccountDescription { get; set; }

        /// <summary>
        /// <para>The name of the database account. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must start with a lowercase letter and end with a lowercase letter or a digit.</description></item>
        /// <item><description>It can contain only lowercase letters, digits, and underscores (_).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_accout</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The password of the database account. The password must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters.</description></item>
        /// <item><description>Special characters include: <c>!@#$%^&amp;*()_+-=</c></description></item>
        /// <item><description>It must be 8 to 32 characters in length.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test_accout1</para>
        /// </summary>
        [NameInMap("AccountPassword")]
        [Validation(Required=false)]
        public string AccountPassword { get; set; }

        /// <summary>
        /// <para>The type of the account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Normal</b>: regular account.</description></item>
        /// <item><description><b>Super</b>: privileged account.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("AccountType")]
        [Validation(Required=false)]
        public string AccountType { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The ID of the Enterprise Edition, Basic Edition, or Data Lakehouse Edition cluster.
        /// &lt;props=&quot;intl&quot;&gt;The ID of the Data Lakehouse Edition cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-bp11q28kvl688****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The database engine. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>AnalyticDB</b> (default): AnalyticDB for MySQL engine.</description></item>
        /// <item><description><b>Clickhouse</b>: wide table engine.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Clickhouse</para>
        /// </summary>
        [NameInMap("Engine")]
        [Validation(Required=false)]
        public string Engine { get; set; }

        /// <summary>
        /// <para>The list of PromQL write permissions.</para>
        /// </summary>
        [NameInMap("PromqlInsertPrivileges")]
        [Validation(Required=false)]
        public string PromqlInsertPrivilegesShrink { get; set; }

        /// <summary>
        /// <para>The percentage of PromQL query nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.6</para>
        /// </summary>
        [NameInMap("PromqlSelectNodePercentage")]
        [Validation(Required=false)]
        public double? PromqlSelectNodePercentage { get; set; }

        /// <summary>
        /// <para>The list of PromQL query permissions.</para>
        /// </summary>
        [NameInMap("PromqlSelectPrivileges")]
        [Validation(Required=false)]
        public string PromqlSelectPrivilegesShrink { get; set; }

        /// <summary>
        /// <para>The list of IDs of the Alibaba Cloud Resource Access Management (RAM) users to be bound. Currently, only one RAM user can be bound.</para>
        /// </summary>
        [NameInMap("RamUserList")]
        [Validation(Required=false)]
        public string RamUserListShrink { get; set; }

        /// <summary>
        /// <para>The name of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_group</para>
        /// </summary>
        [NameInMap("ResourceGroupName")]
        [Validation(Required=false)]
        public string ResourceGroupName { get; set; }

    }

}
