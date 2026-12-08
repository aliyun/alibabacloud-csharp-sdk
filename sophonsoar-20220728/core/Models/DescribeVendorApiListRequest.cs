// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sophonsoar20220728.Models
{
    public class DescribeVendorApiListRequest : TeaModel {
        /// <summary>
        /// <para>The name of the Alibaba Cloud product API. Fuzzy search is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AddAssetCleanConfig</para>
        /// </summary>
        [NameInMap("ApiName")]
        [Validation(Required=false)]
        public string ApiName { get; set; }

        /// <summary>
        /// <para>The keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Create</para>
        /// </summary>
        [NameInMap("KeyWord")]
        [Validation(Required=false)]
        public string KeyWord { get; set; }

        /// <summary>
        /// <para>The page number of the current page. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The product code of the vendor. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>waf</b>: Web Application Firewall (WAF).</description></item>
        /// <item><description><b>cfw</b>: Cloud Firewall.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>waf</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The vendor code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Tencent</b>: Tencent.</description></item>
        /// <item><description><b>HUAWEICLOUD:</b> Huawei.</description></item>
        /// <item><description><b>Azure</b>: Microsoft Azure.</description></item>
        /// <item><description><b>AWS</b>: Amazon Web Services.</description></item>
        /// <item><description><b>Chaitin</b>: Chaitin.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Azure</para>
        /// </summary>
        [NameInMap("VendorCode")]
        [Validation(Required=false)]
        public string VendorCode { get; set; }

    }

}
