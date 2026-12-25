// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class HandleObjectScanEventRequest : TeaModel {
        /// <summary>
        /// <para>The batch processing type for similar alerts. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sha256</b>: By file content.</description></item>
        /// <item><description><b>eventName</b>: By alert name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>sha256</para>
        /// </summary>
        [NameInMap("BatchType")]
        [Validation(Required=false)]
        public string BatchType { get; set; }

        /// <summary>
        /// <para>The event ID. You must specify at least one of the EventId and EventIdList parameters to identify the target scan event to process.</para>
        /// 
        /// <b>Example:</b>
        /// <para>81****</para>
        /// </summary>
        [NameInMap("EventId")]
        [Validation(Required=false)]
        public string EventId { get; set; }

        /// <summary>
        /// <para>The list of event IDs. You must specify at least one of the EventId and EventIdList parameters to identify the target scan event to process.</para>
        /// </summary>
        [NameInMap("EventIdList")]
        [Validation(Required=false)]
        public List<long?> EventIdList { get; set; }

        /// <summary>
        /// <para>The language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The list of whitelist rules. This parameter is valid only when the alert is whitelisted.</para>
        /// </summary>
        [NameInMap("RuleConditionList")]
        [Validation(Required=false)]
        public List<HandleObjectScanEventRequestRuleConditionList> RuleConditionList { get; set; }
        public class HandleObjectScanEventRequestRuleConditionList : TeaModel {
            /// <summary>
            /// <para>The whitelist field. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ossKey</b>: File path.</description></item>
            /// <item><description><b>bucketName</b>: Bucket name.</description></item>
            /// <item><description><b>md5</b>: File MD5.</description></item>
            /// <item><description><b>sha256</b>: File SHA-256.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ossKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The operator. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>contains</b>: Contains.</description></item>
            /// <item><description><b>not_contains</b>: Does not contain.</description></item>
            /// <item><description><b>str_equal</b>: Equals.</description></item>
            /// <item><description><b>str_not_equal</b>: Does not equal.</description></item>
            /// <item><description><b>regex</b>: Regular expression.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>contains</para>
            /// </summary>
            [NameInMap("Operate")]
            [Validation(Required=false)]
            public string Operate { get; set; }

            /// <summary>
            /// <para>The value to match.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sshe</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The target status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Unprocessed.</description></item>
        /// <item><description><b>1</b>: Manually processed.</description></item>
        /// <item><description><b>2</b>: Whitelisted.</description></item>
        /// <item><description><b>3</b>: Ignored.</description></item>
        /// <item><description><b>4</b>: Access denied.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
