// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListConsumersRequest : TeaModel {
        /// <summary>
        /// <para>Searches for continuous text in the consumer description. Leading and trailing spaces and letter cases are ignored. If this parameter is not specified or is empty, the description is not filtered. This condition is intersected with the name, display status, and expiration status filters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order service</para>
        /// </summary>
        [NameInMap("descriptionLike")]
        [Validation(Required=false)]
        public string DescriptionLike { get; set; }

        /// <summary>
        /// <para>The expiration status filter. Valid values: Permanent, InEffect, AboutToExpire, and Expired. You can specify multiple values separated by commas to form a union. If you do not specify this parameter, all consumers are queried. This condition is intersected with the name, description, and display status filters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Expired,AboutToExpire</para>
        /// </summary>
        [NameInMap("expireStatus")]
        [Validation(Required=false)]
        public string ExpireStatus { get; set; }

        /// <summary>
        /// <para>The gateway type filter. Valid values: <b>AI</b> and <b>API</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AI</para>
        /// </summary>
        [NameInMap("gatewayType")]
        [Validation(Required=false)]
        public string GatewayType { get; set; }

        /// <summary>
        /// <para>Specifies whether to return the total count of expiration reminders. Default value: false. The statistics scope is limited only by the current account and the gatewayType parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeExpirationSummary")]
        [Validation(Required=false)]
        public bool? IncludeExpirationSummary { get; set; }

        /// <summary>
        /// <para>Performs a fuzzy search by name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UI-test</para>
        /// </summary>
        [NameInMap("nameLike")]
        [Validation(Required=false)]
        public string NameLike { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The display status filter. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Enabled: Enabled and not expired.</description></item>
        /// <item><description>Disabled: Disabled regardless of expiration.</description></item>
        /// <item><description>Expired: Enabled and expired.
        /// If you do not specify this parameter, all consumers are queried. This condition is intersected with other filter conditions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Enabled</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
