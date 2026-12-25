// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ListInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The database type. For valid values, see <a href="https://help.aliyun.com/document_detail/198106.html">DbType parameter description</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MySQL</para>
        /// </summary>
        [NameInMap("DbType")]
        [Validation(Required=false)]
        public string DbType { get; set; }

        /// <summary>
        /// <para>The environment type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>product</b>: production environment</description></item>
        /// <item><description><b>dev</b>: development environment</description></item>
        /// <item><description><b>pre</b>: pre-release environment</description></item>
        /// <item><description><b>test</b>: test environment</description></item>
        /// <item><description><b>sit</b>: SIT environment</description></item>
        /// <item><description><b>uat</b>: UAT environment</description></item>
        /// <item><description><b>pet</b>: stress testing environment</description></item>
        /// <item><description><b>stag</b>: STAG environment</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>product</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The instance source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PUBLIC_OWN</b>: self-managed instance on the Internet</description></item>
        /// <item><description><b>RDS</b>: ApsaraDB RDS instance</description></item>
        /// <item><description><b>ECS_OWN</b>: self-managed instance on an ECS instance</description></item>
        /// <item><description><b>VPC_IDC</b>: self-managed instance in a VPC-connected IDC</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("InstanceSource")]
        [Validation(Required=false)]
        public string InstanceSource { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>NORMAL</b>: normal</description></item>
        /// <item><description><b>DISABLE</b>: disabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// </summary>
        [NameInMap("InstanceState")]
        [Validation(Required=false)]
        public string InstanceState { get; set; }

        /// <summary>
        /// <para>The network type of the instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CLASSIC</b>: classic network</description></item>
        /// <item><description><b>VPC</b>: VPC</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>VPC</para>
        /// </summary>
        [NameInMap("NetType")]
        [Validation(Required=false)]
        public string NetType { get; set; }

        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. The value cannot exceed 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud account UID of the user who calls the API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21400447956867****</para>
        /// </summary>
        [NameInMap("RealLoginUserUid")]
        [Validation(Required=false)]
        public string RealLoginUserUid { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The search keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("SearchKey")]
        [Validation(Required=false)]
        public string SearchKey { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter instances by security hosting status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Only instances with security hosting enabled are returned.</description></item>
        /// <item><description><b>false</b>: Only instances with security hosting disabled are returned.</description></item>
        /// <item><description>Not specified: Instances are not filtered by security hosting status.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("SellTrust")]
        [Validation(Required=false)]
        public bool? SellTrust { get; set; }

        /// <summary>
        /// <para>The tenant ID. You can call the <a href="https://help.aliyun.com/document_detail/198073.html">GetUserActiveTenant</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3***</para>
        /// </summary>
        [NameInMap("Tid")]
        [Validation(Required=false)]
        public long? Tid { get; set; }

    }

}
