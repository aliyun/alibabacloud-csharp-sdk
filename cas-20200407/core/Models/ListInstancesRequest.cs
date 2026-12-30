// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class ListInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The hosting status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Managed.</description></item>
        /// <item><description>0: Unmanaged.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoReissueFlag")]
        [Validation(Required=false)]
        public int? AutoReissueFlag { get; set; }

        /// <summary>
        /// <para>The CA brand. Valid values: WoSign, CFCA, DigiCert, GeoTrust, GlobalSign, vTrus, and Alibaba.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Digicert</para>
        /// </summary>
        [NameInMap("Brand")]
        [Validation(Required=false)]
        public string Brand { get; set; }

        /// <summary>
        /// <para>The certificate status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>issued</b>: Issued.</description></item>
        /// <item><description><b>revoked</b>: Revoked.</description></item>
        /// <item><description><b>willExpire</b>: About to expire.</description></item>
        /// <item><description><b>expired</b>: Expired.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>issued</para>
        /// </summary>
        [NameInMap("CertificateStatus")]
        [Validation(Required=false)]
        public string CertificateStatus { get; set; }

        /// <summary>
        /// <para>The certificate type. Valid values: DV, OV, and EV.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DV</para>
        /// </summary>
        [NameInMap("CertificateType")]
        [Validation(Required=false)]
        public string CertificateType { get; set; }

        /// <summary>
        /// <para>The paging Settings for the page number of the current page in a paged query. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The instance type. Valid values: BUY (formal certificate) and TEST (test certificate).</para>
        /// 
        /// <b>Example:</b>
        /// <para>BUY</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The keyword for fuzzy match. It matches domain names, instance names, or resource IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-ae******4wia</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to return only instances that meet the server deployment conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Yes.</description></item>
        /// <item><description>0: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ServerDeployFlag")]
        [Validation(Required=false)]
        public int? ServerDeployFlag { get; set; }

        /// <summary>
        /// <para>The paging Settings for the number of instances to return on each page in a paged query. Default value: <b>10</b>. Maximum value: <b>100</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ShowSize")]
        [Validation(Required=false)]
        public int? ShowSize { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>inactive</b>: Pending.</description></item>
        /// <item><description><b>pending</b>: Under review. The latest certificate is submitted for review.</description></item>
        /// <item><description><b>willExpire</b>: The instance is about to expire.</description></item>
        /// <item><description><b>expired</b>: The instance has expired.</description></item>
        /// <item><description><b>refund</b>: Refunded.</description></item>
        /// <item><description><b>normal</b>: Normal.</description></item>
        /// <item><description><b>closed</b>: Closed and unavailable.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>inactive</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The edition type. Valid values: basic (Basic Edition), standard (Standard Edition), professional (Professional Edition), and ultimate (Ultimate Edition).</para>
        /// 
        /// <b>Example:</b>
        /// <para>professional</para>
        /// </summary>
        [NameInMap("VersionType")]
        [Validation(Required=false)]
        public string VersionType { get; set; }

    }

}
