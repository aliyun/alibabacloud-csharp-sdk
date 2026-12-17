// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerReportListRequest : TeaModel {
        /// <summary>
        /// <para>The application type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Customer registration.</description></item>
        /// <item><description>2: Multi-account association.</description></item>
        /// <item><description>3: QR code registration.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ApplyType")]
        [Validation(Required=false)]
        public int? ApplyType { get; set; }

        /// <summary>
        /// <para>The account association type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Cloud association.</description></item>
        /// <item><description>2: MaaS association.</description></item>
        /// <item><description>3: Cloud and MaaS association.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BusinessRelationType")]
        [Validation(Required=false)]
        public int? BusinessRelationType { get; set; }

        /// <summary>
        /// <para>The customer account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_123</para>
        /// </summary>
        [NameInMap("CustomerAccount")]
        [Validation(Required=false)]
        public string CustomerAccount { get; set; }

        /// <summary>
        /// <para>The account ID (customer UID).</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("CustomerPk")]
        [Validation(Required=false)]
        public long? CustomerPk { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The end time of the registration invalidation. The value is a millisecond timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1741008566000</para>
        /// </summary>
        [NameInMap("ReportInvalidTimeEnd")]
        [Validation(Required=false)]
        public long? ReportInvalidTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the registration invalidation. The value is a millisecond timestamp and cannot be later than the end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1727789348000</para>
        /// </summary>
        [NameInMap("ReportInvalidTimeStart")]
        [Validation(Required=false)]
        public long? ReportInvalidTimeStart { get; set; }

        /// <summary>
        /// <para>The name of the registration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhang San customer registration</para>
        /// </summary>
        [NameInMap("ReportName")]
        [Validation(Required=false)]
        public string ReportName { get; set; }

        /// <summary>
        /// <para>The registration status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Applied.</description></item>
        /// <item><description>2: Invalidated.</description></item>
        /// <item><description>3: Associated.</description></item>
        /// <item><description>4: Registered.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ReportStatus")]
        [Validation(Required=false)]
        public int? ReportStatus { get; set; }

        /// <summary>
        /// <para>The end time of the registration. The value is a millisecond timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1741008566000</para>
        /// </summary>
        [NameInMap("ReportTimeEnd")]
        [Validation(Required=false)]
        public long? ReportTimeEnd { get; set; }

        /// <summary>
        /// <para>The start time of the registration. The value is a millisecond timestamp and cannot be later than the end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1727789348000</para>
        /// </summary>
        [NameInMap("ReportTimeStart")]
        [Validation(Required=false)]
        public long? ReportTimeStart { get; set; }

        /// <summary>
        /// <para>The registration type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Purely new (for cloud association or MaaS association).</description></item>
        /// <item><description>2: Public pool without consumption (for cloud association) or customer with an existing account (for MaaS association).</description></item>
        /// <item><description>3: Public pool with consumption (for cloud association).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SceneType")]
        [Validation(Required=false)]
        public int? SceneType { get; set; }

        /// <summary>
        /// <para>The account of the submitter. Exact match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test_123</para>
        /// </summary>
        [NameInMap("SubmittedByAccount")]
        [Validation(Required=false)]
        public string SubmittedByAccount { get; set; }

        /// <summary>
        /// <para>The name of the submitter. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhang San</para>
        /// </summary>
        [NameInMap("SubmittedByName")]
        [Validation(Required=false)]
        public string SubmittedByName { get; set; }

    }

}
