// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class ListUserCertificateOrderRequest : TeaModel {
        /// <summary>
        /// <para>The current page number for pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public long? CurrentPage { get; set; }

        /// <summary>
        /// <para>The keyword for fuzzy search, which matches domain names or corresponding resource IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cert-instanceId</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The resource type. Default value: <b>CPACK</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CPACK</b>: Virtual resource order. Only orders generated from quotas are returned.</description></item>
        /// <item><description><b>BUY</b>: Sales order. Only orders generated from sales are returned. You can ignore this type in most cases.</description></item>
        /// <item><description><b>UPLOAD</b>: Uploaded certificate. Only uploaded certificates are returned.</description></item>
        /// <item><description><b>CERT</b>: Certificate. Both issued and uploaded certificates are returned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CPACK</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        /// <summary>
        /// <para>The resource group ID. You can obtain the ID by calling the <a href="https://help.aliyun.com/document_detail/2716559.html">ListResources</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-ae******4wia</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page. Default value: 50.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ShowSize")]
        [Validation(Required=false)]
        public long? ShowSize { get; set; }

        /// <summary>
        /// <para>The order status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PAYED</b>: Pending application. This value is valid when OrderType is set to CPACK or BUY.</description></item>
        /// <item><description><b>CHECKING</b>: Under review. This value is valid when OrderType is set to CPACK or BUY.</description></item>
        /// <item><description><b>CHECKED_FAIL</b>: Review failed. This value is valid when OrderType is set to CPACK or BUY.</description></item>
        /// <item><description><b>ISSUED</b>: Issued.</description></item>
        /// <item><description><b>WILLEXPIRED</b>: Expiring soon.</description></item>
        /// <item><description><b>EXPIRED</b>: Expired.</description></item>
        /// <item><description><b>NOTACTIVATED</b>: Not activated. This value is valid when OrderType is set to CPACK or BUY.</description></item>
        /// <item><description><b>REVOKED</b>: Revoked. This value is valid when OrderType is set to CPACK or BUY.</description></item>
        /// </list>
        /// <para>If OrderType is set to CERT or UPLOAD and Status is left empty, valid certificates, including issued and expiring certificates, are returned by default. If OrderType is set to CPACK or BUY and Status is left empty, all orders are returned by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ISSUED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
