// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoom : TeaModel {
        /// <summary>
        /// <para>该 Clean Room 允许使用的计算运行时类型列表，创建后不可修改，当前支持 MANAGED_SANDBOX。</para>
        /// </summary>
        [NameInMap("allowedRuntimes")]
        [Validation(Required=false)]
        public List<string> AllowedRuntimes { get; set; }

        /// <summary>
        /// <para>当前调用方所属账号在该 Clean Room 中的参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("callerAlias")]
        [Validation(Required=false)]
        public string CallerAlias { get; set; }

        /// <summary>
        /// <para>当前调用方是否拥有该 Clean Room 的分析运行权限（EXECUTE_CLEAN_ROOM_TASK），仅 GetCleanRoom 和 UpdateCleanRoom 返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("callerCanExecute")]
        [Validation(Required=false)]
        public bool? CallerCanExecute { get; set; }

        /// <summary>
        /// <para>当前调用方是否拥有该 Clean Room 的管理权限（主账号或具备租户管理权限的调用方返回 true），仅 GetCleanRoom 和 UpdateCleanRoom 返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("callerCanManage")]
        [Validation(Required=false)]
        public bool? CallerCanManage { get; set; }

        /// <summary>
        /// <para>当前调用方所属账号在该 Clean Room 中的成员状态，取值：INVITED（待接受邀请）、JOINED（已加入）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>JOINED</para>
        /// </summary>
        [NameInMap("callerStatus")]
        [Validation(Required=false)]
        public string CallerStatus { get; set; }

        /// <summary>
        /// <para>Clean Room 唯一标识，由服务端生成，格式为 cr- 加 UUID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("cleanRoomId")]
        [Validation(Required=false)]
        public string CleanRoomId { get; set; }

        /// <summary>
        /// <para>Clean Room 名称，在创建者账号内唯一，创建后不可修改。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_analytics_room</para>
        /// </summary>
        [NameInMap("cleanRoomName")]
        [Validation(Required=false)]
        public string CleanRoomName { get; set; }

        /// <summary>
        /// <para>Clean Room 内全部参与方信息（含创建者与被邀请方），仅 GetCleanRoom 和 UpdateCleanRoom 返回。</para>
        /// </summary>
        [NameInMap("collaborators")]
        [Validation(Required=false)]
        public List<CleanRoomCollaborator> Collaborators { get; set; }

        /// <summary>
        /// <para>Clean Room 备注信息，最长 256 个字符。</para>
        /// 
        /// <b>Example:</b>
        /// <para>多方联合营销分析空间</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>Clean Room 创建时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>创建该 Clean Room 的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>由空间创建者配置的分析结果输出目标列表，仅向已加入（JOINED）参与方在 GetCleanRoom 和 UpdateCleanRoom 中返回。</para>
        /// </summary>
        [NameInMap("outputDestinations")]
        [Validation(Required=false)]
        public List<CleanRoomOutputDestination> OutputDestinations { get; set; }

        /// <summary>
        /// <para>创建该 Clean Room 的阿里云主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>创建该 Clean Room 的阿里云主账号 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("ownerTenantId")]
        [Validation(Required=false)]
        public long? OwnerTenantId { get; set; }

        /// <summary>
        /// <para>Clean Room 当前状态，取值：ACTIVE（正常运行）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACTIVE</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Clean Room 最近一次更新时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>最近一次更新该 Clean Room 的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

    }

}
