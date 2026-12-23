// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20221216.Models
{
    public class SubscriptionBillRequest : TeaModel {
        /// <summary>
        /// <para>The starting month for pushing bills.
        /// Format: yyyy-MM.</para>
        /// <para>After the subscription succeeds, the system automatically pushes the data from the starting billing cycle to the current time. A maximum of six months of recent data (including the current month) can be pushed. If the period exceeds six months, the subscription is invalid.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-10</para>
        /// </summary>
        [NameInMap("BeginBillingCycle")]
        [Validation(Required=false)]
        public string BeginBillingCycle { get; set; }

        /// <summary>
        /// <para>The format of the bill file. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>csv</description></item>
        /// <item><description>parquet</description></item>
        /// </list>
        /// <para>If you subscribe to multiple file types, use different buckets for the subscriptions to prevent files from being overwritten.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>csv</para>
        /// </summary>
        [NameInMap("BillFormat")]
        [Validation(Required=false)]
        public string BillFormat { get; set; }

        /// <summary>
        /// <para>The UID of the account to which the OSS bucket for storing the files belongs.</para>
        /// <para>If the subscription is made by a partner and the files need to be pushed to the OSS bucket of a subordinate partner account, this account must be the subordinate partner account of the partner account, and the <a href="https://ram.console.aliyun.com/?spm=api-workbench.API%20Document.0.0.68c71e0fhmTSJp#/role/authorize?request=%7B%22Requests%22:%20%7B%22request1%22:%20%7B%22RoleName%22:%20%22AliyunConsumeDump2OSSRole%22,%20%22TemplateId%22:%20%22Dump2OSSRole%22%7D%7D,%20%22ReturnUrl%22:%20%22https:%2F%2Fusercenter2.aliyun.com%22,%20%22Service%22:%20%22Consume%22%7D">AliyunConsumeDump2OSSRole</a> permission must be granted to the subordinate partner account. </para>
        /// <para>If the subscription is made by a partner and the files are pushed to the OSS bucket of the partner account, the <a href="https://ram.console.aliyun.com/?spm=api-workbench.API%20Document.0.0.68c71e0fhmTSJp#/role/authorize?request=%7B%22Requests%22:%20%7B%22request1%22:%20%7B%22RoleName%22:%20%22AliyunConsumeDump2OSSRole%22,%20%22TemplateId%22:%20%22Dump2OSSRole%22%7D%7D,%20%22ReturnUrl%22:%20%22https:%2F%2Fusercenter2.aliyun.com%22,%20%22Service%22:%20%22Consume%22%7D">AliyunConsumeDump2OSSRole</a> permission must be granted to the partner account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5569414254138836</para>
        /// </summary>
        [NameInMap("BucketOwnerId")]
        [Validation(Required=false)]
        public long? BucketOwnerId { get; set; }

        /// <summary>
        /// <para>The name of the OSS bucket that stores the bills.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bill-bucket</para>
        /// </summary>
        [NameInMap("SubscribeBucket")]
        [Validation(Required=false)]
        public string SubscribeBucket { get; set; }

        /// <summary>
        /// <para>The threshold for the number of bill data rows in a single file. If the number of rows exceeds this threshold, the data is automatically split into multiple files. The naming convention for the split files is <c>uid_billType_billCycle_SquenceNo_fileNo</c>.</para>
        /// <para>If the file names are identical except for the fileNo parameter, the files are considered to be of the same billing cycle and the same type, and are multiple files generated due to splitting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100000</para>
        /// </summary>
        [NameInMap("SubscribeSegmentSize")]
        [Validation(Required=false)]
        public int? SubscribeSegmentSize { get; set; }

        /// <summary>
        /// <para>The subscription type. Valid values: </para>
        /// <list type="bullet">
        /// <item><description>EndUserInstanceDaily: customer instance daily bill.</description></item>
        /// <item><description>EndUserlnstanceMonthly: customer instance monthly bill.</description></item>
        /// <item><description>PartnerInstanceDaily: partner instance daily bill.</description></item>
        /// <item><description>PartnerInstanceMonthly: partner instance monthly bill.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PartnerInstanceMonthly</para>
        /// </summary>
        [NameInMap("SubscribeType")]
        [Validation(Required=false)]
        public string SubscribeType { get; set; }

    }

}
