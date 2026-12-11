// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class VisitListRequest : TeaModel {
        /// <summary>
        /// <para>The name of the visitor.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc</para>
        /// </summary>
        [NameInMap("CreatorName")]
        [Validation(Required=false)]
        public string CreatorName { get; set; }

        /// <summary>
        /// <para>The customer name. Fuzzy match is supported. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>XXXX Co., Ltd</para>
        /// </summary>
        [NameInMap("CustomerName")]
        [Validation(Required=false)]
        public string CustomerName { get; set; }

        /// <summary>
        /// <para>The customer UID. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5625862916391497</para>
        /// </summary>
        [NameInMap("CustomerUid")]
        [Validation(Required=false)]
        public long? CustomerUid { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The status of the visit note.</para>
        /// <list type="bullet">
        /// <item><description>2: No note recorded.</description></item>
        /// <item><description>3: Note recorded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The lower limit of the visit plan start date. Format: yyyy-MM-dd. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-01-01</para>
        /// </summary>
        [NameInMap("VisitBeginDate")]
        [Validation(Required=false)]
        public string VisitBeginDate { get; set; }

        /// <summary>
        /// <para>The upper limit of the visit plan start date. Format: yyyy-MM-dd. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-01</para>
        /// </summary>
        [NameInMap("VisitEndDate")]
        [Validation(Required=false)]
        public string VisitEndDate { get; set; }

        /// <summary>
        /// <para>The visit ID. Exact match is supported. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("VisitId")]
        [Validation(Required=false)]
        public long? VisitId { get; set; }

    }

}
