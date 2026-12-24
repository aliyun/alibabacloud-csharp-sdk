// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class AddInstallCodeRequest : TeaModel {
        /// <summary>
        /// <para>The expiration date of the installation verification code. The value is a 13-digit timestamp.</para>
        /// <remarks>
        /// <para>The installation verification code can only be used within its validity period. An expired installation verification code cannot be used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1680257463853</para>
        /// </summary>
        [NameInMap("ExpiredDate")]
        [Validation(Required=false)]
        public long? ExpiredDate { get; set; }

        /// <summary>
        /// <para>The ID of the group to which the asset is to be bound.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeAllGroups~~">DescribeAllGroups</a> operation to query the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8076980</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to create an image. Default value: <b>false</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b>: No</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: Yes</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("OnlyImage")]
        [Validation(Required=false)]
        public bool? OnlyImage { get; set; }

        /// <summary>
        /// <para>The operating system of the instance. Default value: <b>linux</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>linux</b>: Linux</para>
        /// </description></item>
        /// <item><description><para><b>windows</b>: Windows</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("Os")]
        [Validation(Required=false)]
        public string Os { get; set; }

        /// <summary>
        /// <para>The ID of the PrivateLink endpoint.</para>
        /// 
        /// <b>Example:</b>
        /// <para>72845</para>
        /// </summary>
        [NameInMap("PrivateLinkId")]
        [Validation(Required=false)]
        public long? PrivateLinkId { get; set; }

        /// <summary>
        /// <para>The name of the proxy cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>proxy_test</para>
        /// </summary>
        [NameInMap("ProxyCluster")]
        [Validation(Required=false)]
        public string ProxyCluster { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The name of the service provider of the asset. Default value: <b>ALIYUN</b>.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeVendorList~~">DescribeVendorList</a> operation to query the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ALIYUN</para>
        /// </summary>
        [NameInMap("VendorName")]
        [Validation(Required=false)]
        public string VendorName { get; set; }

    }

}
