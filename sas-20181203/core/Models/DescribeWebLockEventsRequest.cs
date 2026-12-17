// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeWebLockEventsRequest : TeaModel {
        /// <summary>
        /// <para>The UID of the Alibaba Cloud account. This parameter is automatically populated by the POP gateway based on the caller identity. If you explicitly specify a value, the specified value is used. If this parameter is empty, an invalid parameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("AliUid")]
        [Validation(Required=false)]
        public long? AliUid { get; set; }

        /// <summary>
        /// <para>The channel BID. This parameter is automatically populated by the POP gateway based on the caller identity and is not consumed by this operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>26842</b>: China site.</description></item>
        /// <item><description><b>26888</b>: International site.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Bid")]
        [Validation(Required=false)]
        public string Bid { get; set; }

        /// <summary>
        /// <para>The page number of the returned page. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies whether the queried web tamper-proofing events are handled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>n</b>: Not handled.</description></item>
        /// <item><description><b>y</b>: Handled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>n</para>
        /// </summary>
        [NameInMap("Dealed")]
        [Validation(Required=false)]
        public string Dealed { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The event IDs are consumed by the ModifyWebLockOperateEvents operation. Separate multiple event IDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>3555953980</para>
        /// </summary>
        [NameInMap("EventIds")]
        [Validation(Required=false)]
        public string EventIds { get; set; }

        /// <summary>
        /// <para>The name of the web tamper-proofing event. Fuzzy match is supported. You can specify a partial string of the full event name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>异常添加文件</b>: Abnormal file addition event.</description></item>
        /// <item><description><b>异常修改文件</b>: Abnormal file modification event.</description></item>
        /// <item><description><b>异常删除文件</b>: Abnormal file deletion event.<remarks>
        /// <para>If the language is set to English (Lang=en), the valid values are <b>File Added</b>, <b>File Modified</b>, and <b>File Deleted</b>. If you specify a value that does not match any event, an empty list is returned.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>异常修改文件</para>
        /// </summary>
        [NameInMap("EventName")]
        [Validation(Required=false)]
        public string EventName { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The data source identifier. Set the value to <b>sas</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas</para>
        /// </summary>
        [NameInMap("From")]
        [Validation(Required=false)]
        public string From { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The end time of the event occurrence range used by the web tamper-proofing event statistics operation. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1657244824669</para>
        /// </summary>
        [NameInMap("GmtEventEndTs")]
        [Validation(Required=false)]
        public long? GmtEventEndTs { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The start time of the event occurrence range used by the web tamper-proofing event statistics operation. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1657244824669</para>
        /// </summary>
        [NameInMap("GmtEventStartTs")]
        [Validation(Required=false)]
        public long? GmtEventStartTs { get; set; }

        /// <summary>
        /// <para>The IDs of the asset groups. Separate multiple IDs with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeAllGroups~~">DescribeAllGroups</a> operation to query the asset group IDs.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>18768</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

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
        /// <para>The vulnerability priority of the event. Separate multiple priorities with commas (,). Only <b>medium</b> (medium-risk) is supported. The specified value must include medium. Otherwise, an empty list is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>medium</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public string Level { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The event handling operation type is consumed by the ModifyWebLockOperateEvents operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>mark_mis_info</b>: Mark as false positive.</description></item>
        /// <item><description><b>rm_mark_mis_info</b>: Unmark as false positive.</description></item>
        /// <item><description><b>offline_handled</b>: Handled offline.</description></item>
        /// <item><description><b>whitelist</b>: Add to whitelist.</description></item>
        /// <item><description><b>rm_whitelist</b>: Remove from whitelist.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>whitelist</para>
        /// </summary>
        [NameInMap("Operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

        /// <summary>
        /// <para>The number of tamper-proofing events to return on each page during a paged query. Default value: <b>10</b>. If you specify a value less than or equal to 0 or greater than 1,000,000, the default value 10 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The name of the process.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cron</para>
        /// </summary>
        [NameInMap("ProcessName")]
        [Validation(Required=false)]
        public string ProcessName { get; set; }

        /// <summary>
        /// <para>The name of the asset.</para>
        /// <remarks>
        /// <para>Call the <a href="~~DescribeCloudCenterInstances~~">DescribeCloudCenterInstances</a> operation to query the asset name.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>test-ecs</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        /// <summary>
        /// <para>The statuses of the events. Separate multiple statuses with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Not handled.</description></item>
        /// <item><description><b>2</b>: Ignored.</description></item>
        /// <item><description><b>4</b>: Handled offline.</description></item>
        /// <item><description><b>8</b>: False positive.</description></item>
        /// <item><description><b>10</b>: Added to whitelist.</description></item>
        /// <item><description><b>16</b>: Handling.</description></item>
        /// <item><description><b>32</b>: Defended.</description></item>
        /// <item><description><b>64</b>: Invalidated.</description></item>
        /// <item><description><b>128</b>: Deleted.</description></item>
        /// <item><description><b>512</b>: Automatically handled.<remarks>
        /// <para>If both Dealed and StatusList are specified, the intersection of the corresponding status sets is used.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1,2</para>
        /// </summary>
        [NameInMap("StatusList")]
        [Validation(Required=false)]
        public string StatusList { get; set; }

        /// <summary>
        /// <para>The IDs of the asset tags. Separate multiple IDs with commas (,).</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeGroupedTags~~">DescribeGroupedTags</a> operation to query the asset tag IDs.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3897941</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public string Tag { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TimeBegin")]
        [Validation(Required=false)]
        public long? TimeBegin { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TimeEnd")]
        [Validation(Required=false)]
        public long? TimeEnd { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The UUID of the asset instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>49e25e0f-bb51-4a5a-a1b3-13a4ddaa****</para>
        /// </summary>
        [NameInMap("Uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

        /// <summary>
        /// <para>Reserved parameter. This operation does not consume this parameter, and any value does not affect the query result. The UUIDs of the asset instances. Separate multiple UUIDs with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>bb5d2484-f10e-450d-8917-3e79667e****,0e7c2fcd-7100-42c7-a21a-db6e4f32****</para>
        /// </summary>
        [NameInMap("Uuids")]
        [Validation(Required=false)]
        public string Uuids { get; set; }

    }

}
